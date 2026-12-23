namespace SkillAI.Shared.Dtos.Projects
{
    public class ProjectSubmitResponse
    {
        public Guid ProjectId { get; set; }
        public string SubmittedRepoUrl { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public decimal CodeQuality { get; set; }
        public string? AiComments { get; set; }
        public int XpEarned { get; set; }
        public int TotalXp { get; set; }
        public ICollection<Guid> CompletedSkillIds { get; set; } = [];
    }
}