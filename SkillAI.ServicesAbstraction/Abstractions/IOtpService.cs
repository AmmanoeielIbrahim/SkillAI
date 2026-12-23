namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IOtpService
    {
        Task SendOtp(Guid userId, string email);

        Task<bool> VerifyOtp(Guid userId, string otp, bool confirmEmail = false);
    }
}