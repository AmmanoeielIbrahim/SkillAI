namespace SkillAI.Shared.Dtos.Projects
{
    public class ProjectResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Requirements { get; set; }
        public string? SubmittedRepoUrl { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? CodeQuality { get; set; }
        public string? AiComments { get; set; }
        public Guid TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
    }
}
