namespace SkillAI.Core.Models
{
    public class CareerAssessmentAnswer
    {
        public Guid Id { get; set; }

        #region Relations

        public Guid AssessmentAttemptId { get; set; }
        public AssessmentAttempt AssessmentAttempt { get; set; } = default!;

        public Guid CareerQuestionId { get; set; }
        public CareerQuestion CareerQuestion { get; set; } = default!;

        public Guid? QuestionOptionId { get; set; }
        public QuestionOption? QuestionOption { get; set; } = default!;

        #endregion Relations
    }
}