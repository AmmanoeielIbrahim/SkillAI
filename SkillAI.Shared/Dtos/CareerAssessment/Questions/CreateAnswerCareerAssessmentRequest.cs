namespace SkillAI.Shared.Dtos.CareerAssessment.Questions
{
    public class CreateAnswerCareerAssessmentRequest
    {
        public string Content { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
