using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.User
{
    public record ProfileStudentResponse
    {
        public Guid Id { get; init; }
        public int StreakCount { get; init; }
        public DateOnly LastLogin { get; init; }
        public int DailyMinutes { get; init; }
        public int XP { get; init; }
        public decimal ProgressPercentage { get; init; }
        public UserLevel Level { get; init; }
        public string? CareerName { get; init; }
    }
}