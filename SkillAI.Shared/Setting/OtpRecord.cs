namespace SkillAI.Shared.Setting
{
    public record OtpRecord(string Hash, DateTime ExpiresAt, int Attempts);
}