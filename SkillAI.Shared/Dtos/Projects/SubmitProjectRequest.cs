namespace SkillAI.Shared.Dtos.Projects
{
    public class SubmitProjectRequest
    {
        public Guid ProjectId { get; set; }
        public string RepoUrl { get; set; } = string.Empty;
    }
}
