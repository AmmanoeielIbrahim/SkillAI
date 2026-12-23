namespace SkillAI.Shared.Dtos.CareerAssessment.Questions
{
    public class CreateQuestionCareerAssessmentRequest
    {
        public string Content { get; set; } = string.Empty;
        public string? ExplanationAnswer { get; set; }
        public int Score { get; set; }
        public Guid SkillId { get; set; }

        public ICollection<CreateAnswerCareerAssessmentRequest> Answers { get; set; } = [];
    }
}
