namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public record CareerAssessmentQuestionResponse
    {
        public Guid Id { get; init; }
        public string Content { get; init; } = string.Empty;
        public int Score { get; init; }
        public Guid? UserAnswerId { get; init; }
        public ICollection<CareerAssessmentAnswerOptionResponse> Answers { get; init; } = [];
    }
}