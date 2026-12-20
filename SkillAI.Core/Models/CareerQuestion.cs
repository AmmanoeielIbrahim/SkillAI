namespace SkillAI.Core.Models
{
    public class CareerQuestion
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        #region Relations

        public ICollection<QuestionOption> Options { get; set; } = [];

        #endregion Relations
    }
}