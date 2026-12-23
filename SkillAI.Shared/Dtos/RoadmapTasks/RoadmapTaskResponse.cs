using SkillAI.Shared.Dtos.Projects;

namespace SkillAI.Shared.Dtos.RoadmapTasks
{
    public class RoadmapTaskResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalWeeks { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public bool IsFinished { get; set; }
        public ICollection<RoadmapTaskSkillResponse> Skills { get; set; } = [];
        public ProjectResponse? Project { get; set; }
    }

    public class RoadmapTaskSkillResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
