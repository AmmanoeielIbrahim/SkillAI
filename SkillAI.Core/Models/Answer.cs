namespace SkillAI.Core.Models
{
    public class Answer
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }

        #region Relations

        public Guid QuestionId { get; set; }
        public Question Question { get; set; } = default!;

        #endregion Relations
    }
}
