namespace SkillAI.Core.Models
{
    public class AssessmentAnswer
    {
        public Guid Id { get; set; }

        #region Relations

        public Guid AssessmentId { get; set; }
        public Assessment Assessment { get; set; } = default!;

        public Guid QuestionId { get; set; }
        public Question Question { get; set; } = default!;

        public Guid AnswerId { get; set; }
        public Answer Answer { get; set; } = default!;

        #endregion Relations
    }
}
