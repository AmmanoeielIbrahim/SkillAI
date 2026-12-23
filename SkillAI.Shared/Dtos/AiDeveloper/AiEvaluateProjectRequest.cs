using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.AiDeveloper
{
    public class AiEvaluateProjectRequest
    {
        public string RepoUrl { get; set; } = string.Empty;
        public UserLevel UserLevel { get; set; }
        public decimal UserDailyHours { get; set; }
        public AiEvaluateRoadmapTaskDto RoadmapTask { get; set; } = default!;
        public AiEvaluateProjectDto Project { get; set; } = default!;
    }

    public class AiEvaluateRoadmapTaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalWeeks { get; set; }
        public ICollection<Guid> SkillIds { get; set; } = [];
    }

    public class AiEvaluateProjectDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Requirements { get; set; }
    }
}
