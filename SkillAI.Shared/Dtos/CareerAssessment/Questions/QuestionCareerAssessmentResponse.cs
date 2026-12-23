namespace SkillAI.Shared.Dtos.CareerAssessment.Questions
{
    public class QuestionCareerAssessmentResponse
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ExplanationAnswer { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Score { get; set; }
        public Guid SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;

        public ICollection<AnswerCareerAssessmentResponse> Answers { get; set; } = [];
    }

    public class AnswerCareerAssessmentResponse
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
