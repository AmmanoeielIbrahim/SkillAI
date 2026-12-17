namespace SkillAI.Core.Models
{
    public class RoadmapTask
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalWeeks { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public Profile UserProfile { get; set; } = default!;
        public ICollection<Skill> Skills { get; set; } = [];

        #endregion Relations
    }
}