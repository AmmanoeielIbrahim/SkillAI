namespace SkillAI.Core.Models
{
    public class Question
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ExplanationAnswer { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int Score { get; set; }

        #region Relations

        public Guid SkillId { get; set; }
        public Skill Skill { get; set; } = default!;

        public Guid AssessmentId { get; set; }
        public Assessment Assessment { get; set; } = default!;
        public ICollection<Answer> Answers { get; set; } = [];

        #endregion Relations
    }
}