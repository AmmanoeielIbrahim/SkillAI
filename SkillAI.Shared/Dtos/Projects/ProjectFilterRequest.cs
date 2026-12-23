namespace SkillAI.Shared.Dtos.Projects
{
    public class ProjectFilterRequest
    {
        public string? Search { get; set; }
        public bool? IsSubmitted { get; set; }
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}
