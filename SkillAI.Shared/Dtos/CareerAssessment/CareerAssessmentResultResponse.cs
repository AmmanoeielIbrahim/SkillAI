using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public record CareerAssessmentResultResponse
    {
        public int TotalScore { get; init; }
        public int MaxScore { get; init; }
        public decimal Percentage { get; init; }
        public UserLevel Level { get; init; }
        public DateTime FinishedAt { get; init; }
    }
}