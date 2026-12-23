using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SkillAI.Shared.Setting;
using System.Security.Cryptography;
using System.Text;

namespace SkillAI.Services.Implementation
{
    public class OtpService(IMemoryCache _cache, IConfiguration config,
        IEmailService _emailService, UserManager<User> _userManager, IWebHostEnvironment _environment) : IOtpService
    {
        private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(10);
        private const int MaxAttempts = 3;
        private static readonly object _verifyLock = new();

        private readonly byte[] _secret = Encoding.UTF8.GetBytes(!string.IsNullOrWhiteSpace(config["Otp:Secret"])
            ? config["Otp:Secret"]! : throw new InvalidOperationException("Otp:Secret configuration is missing."));

        private static string Key(Guid userId) => $"OTP_KEY:{userId.ToString()}";

        private string Hash(Guid userId, string otp)
        {
            using var hmac = new HMACSHA256(_secret);
            var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{userId.ToString()}:{otp}"));
            return Convert.ToHexString(bytes);
        }

        public async Task SendOtp(Guid userId, string email)
        {
            var otp = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString("D6");
            var record = new OtpRecord(Hash(userId, otp), DateTime.UtcNow.Add(Ttl), 0);
            _cache.Set(Key(userId), record, Ttl);
            var targetEmail = _environment.IsDevelopment() && !string.IsNullOrWhiteSpace(config["Admin:Email"])
                ? config["Admin:Email"]!
                : email;
            var htmlBody = BuildOtpEmailHtml(otp);
            await _emailService.SendEmailAsync(targetEmail, "SkillAI - Your Verification Code", htmlBody);
        }

        private static string BuildOtpEmailHtml(string otp) => $$"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="UTF-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1.0" />
              <title>Verification Code</title>
            </head>
            <body style="margin:0;padding:0;background-color:#f4f6f9;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;">
              <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background-color:#f4f6f9;padding:40px 16px;">
                <tr>
                  <td align="center">
                    <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:480px;background-color:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 4px 16px rgba(15,23,42,0.08);">
                      <tr>
                        <td style="background:linear-gradient(135deg,#2563eb,#4f46e5);padding:28px 32px;text-align:center;">
                          <h1 style="margin:0;color:#ffffff;font-size:24px;font-weight:700;letter-spacing:0.5px;">SkillAI</h1>
                          <p style="margin:6px 0 0;color:#dbeafe;font-size:13px;">Account Verification</p>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:32px;text-align:center;">
                          <h2 style="margin:0 0 12px;color:#0f172a;font-size:20px;font-weight:600;">Verify your email address</h2>
                          <p style="margin:0 0 24px;color:#475569;font-size:14px;line-height:1.6;">
                            Use the verification code below to complete your request. This code is valid for <strong>10 minutes</strong>.
                          </p>
                          <div style="display:inline-block;padding:16px 32px;background-color:#f1f5f9;border:1px solid #e2e8f0;border-radius:10px;margin-bottom:24px;">
                            <span style="font-size:32px;font-weight:700;letter-spacing:8px;color:#1e293b;font-family:'Courier New',monospace;">{{otp}}</span>
                          </div>
                          <p style="margin:0;color:#64748b;font-size:12px;line-height:1.6;">
                            If you didn't request this code, you can safely ignore this email. Never share your code with anyone.
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style="background-color:#f8fafc;padding:16px 32px;text-align:center;border-top:1px solid #e2e8f0;">
                          <p style="margin:0;color:#94a3b8;font-size:12px;">&copy; {{DateTime.UtcNow.Year}} SkillAI. All rights reserved.</p>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;

        public async Task<bool> VerifyOtp(Guid userId, string otp, bool confirmEmail = false)
        {
            var cacheKey = Key(userId);
            bool isMatch;

            lock (_verifyLock)
            {
                if (!_cache.TryGetValue(cacheKey, out OtpRecord? record) || record is null)
                    return false;

                if (DateTime.UtcNow > record.ExpiresAt || record.Attempts >= MaxAttempts)
                {
                    _cache.Remove(cacheKey);
                    return false;
                }

                record = record with { Attempts = record.Attempts + 1 };
                var remainingTtl = record.ExpiresAt - DateTime.UtcNow;
                if (remainingTtl > TimeSpan.Zero)
                    _cache.Set(cacheKey, record, remainingTtl);

                var input = Encoding.UTF8.GetBytes(Hash(userId, otp));
                var saved = Encoding.UTF8.GetBytes(record.Hash);

                isMatch = CryptographicOperations.FixedTimeEquals(input, saved);
                if (isMatch)
                    _cache.Remove(cacheKey);
            }

            if (!isMatch) return false;

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null)
                return false;

            if (confirmEmail && !user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return false;
            }

            return true;
        }
    }
}