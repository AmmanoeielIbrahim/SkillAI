using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.Student
{
    public record StudentResponse
    {
        public Guid UserId { get; init; }
        public int StreakCount { get; init; }
        public int MaxStreak { get; init; }
        public DateOnly? LastLogin { get; init; }
        public int DailyMinutes { get; init; }
        public int XP { get; init; }
        public decimal ProgressPercentage { get; init; }
        public UserLevel Level { get; init; }
        public string? CareerName { get; init; }
        public string? TrackName { get; init; }
    }
}