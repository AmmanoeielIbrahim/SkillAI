namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public record CareerAssessmentTestResponse
    {
        public Guid AssessmentId { get; init; }
        public DateTime? StartedAt { get; init; }
        public DateTime? FinishedAt { get; init; }
        public int? TotalScore { get; init; }
        public int? MyScore { get; init; }
        public ICollection<CareerAssessmentQuestionResponse> Questions { get; init; } = [];
    }
}