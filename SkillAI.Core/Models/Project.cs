namespace SkillAI.Core.Models
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Requirements { get; set; }
        public string? SubmittedRepoUrl { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? CodeQuality { get; set; }
        public string? AiComments { get; set; }

        #region Relations

        public Guid TaskId { get; set; }
        public RoadmapTask RoadmapTask { get; set; } = default!;

        #endregion Relations
    }
}