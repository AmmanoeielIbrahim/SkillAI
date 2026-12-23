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
            await _emailService.SendEmailAsync(targetEmail, "Verify OTP.", otp);
        }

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