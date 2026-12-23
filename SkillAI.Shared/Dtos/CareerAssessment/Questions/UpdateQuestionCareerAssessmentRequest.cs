namespace SkillAI.Shared.Dtos.CareerAssessment.Questions
{
    public class UpdateQuestionCareerAssessmentRequest
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ExplanationAnswer { get; set; }
        public bool IsActive { get; set; } = true;
        public int Score { get; set; }
        public Guid SkillId { get; set; }

        public ICollection<UpdateAnswerCareerAssessmentRequest> Answers { get; set; } = [];
    }

    public class UpdateAnswerCareerAssessmentRequest
    {
        public Guid? Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
