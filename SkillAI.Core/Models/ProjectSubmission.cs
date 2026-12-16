namespace SkillAI.Core.Models
{
    public class ProjectSubmission
    {
        public Guid Id { get; set; }
        public string RepoUrl { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public double Codequality { get; set; }
        public string? AiComments { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = default!;

        #endregion Relations
    }
}