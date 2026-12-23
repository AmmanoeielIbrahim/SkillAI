namespace SkillAI.Shared.Dtos.AiDeveloper
{
    public class AiGenerateRoadmapResponse
    {
        public AiRoadmapTaskDto RoadmapTask { get; set; } = default!;
        public AiProjectDto Project { get; set; } = default!;
    }

    public class AiRoadmapTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public int TotalWeeks { get; set; }
        public ICollection<Guid> SkillIds { get; set; } = [];
    }

    public class AiProjectDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Requirements { get; set; }
    }
}
