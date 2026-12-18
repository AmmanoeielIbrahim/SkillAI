using Microsoft.Extensions.Options;
using Resend;
using SkillAI.Shared.Setting;

namespace SkillAI.Services.Implementation
{
    public sealed class ResendEmailService(IResend resend, IOptions<ResendMailing> _options) : IEmailService
    {
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var message = new EmailMessage
            {
                From = _options.Value.From,
                Subject = subject,
                HtmlBody = body
            };
            message.To.Add(to);
            await resend.EmailSendAsync(message);
        }
    }
}