namespace SkillAI.Shared.Dtos.CareerAssessment.Questions
{
    public class GenerateAssessmentQuestionsRequest
    {
        public ICollection<Guid> SkillIds { get; set; } = [];
        public int QuestionsPerSkill { get; set; } = 3;
    }

    public class GenerateQuestionsResultResponse
    {
        public int CreatedCount { get; set; }
        public ICollection<Guid> QuestionIds { get; set; } = [];
    }
}
