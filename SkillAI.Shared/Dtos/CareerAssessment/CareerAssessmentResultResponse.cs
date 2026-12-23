using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public record CareerAssessmentResultResponse
    {
        public int TotalScore { get; init; }
        public int MyScore { get; init; }
        public decimal Percentage { get; init; }
        public UserLevel Level { get; init; }
        public int XpEarned { get; init; }
        public int TotalXp { get; init; }
        public DateTime FinishedAt { get; init; }
    }
}