namespace SkillAI.Core.Models
{
    public class Task
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalWeeks { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinshedAt { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = default!;

        #endregion Relations
    }
}