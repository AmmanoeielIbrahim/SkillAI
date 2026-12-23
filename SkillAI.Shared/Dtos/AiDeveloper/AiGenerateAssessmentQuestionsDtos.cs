namespace SkillAI.Shared.Dtos.AiDeveloper
{
    public class AiGenerateAssessmentQuestionsRequest
    {
        public int QuestionsPerSkill { get; set; } = 3;
        public ICollection<AiSkillItemDto> Skills { get; set; } = [];
    }

    public class AiSkillItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class AiGenerateAssessmentQuestionsResponse
    {
        public ICollection<AiGeneratedAssessmentQuestionDto> Questions { get; set; } = [];
    }

    public class AiGeneratedAssessmentQuestionDto
    {
        public string Content { get; set; } = string.Empty;
        public string? ExplanationAnswer { get; set; }
        public int Score { get; set; }
        public Guid SkillId { get; set; }
        public ICollection<AiGeneratedAnswerDto> Answers { get; set; } = [];
    }

    public class AiGeneratedAnswerDto
    {
        public string Content { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
