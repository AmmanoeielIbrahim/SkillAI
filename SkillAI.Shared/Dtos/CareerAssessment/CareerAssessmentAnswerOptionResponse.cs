namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public record CareerAssessmentAnswerOptionResponse
    {
        public Guid Id { get; init; }
        public string Content { get; init; } = string.Empty;
    }
}