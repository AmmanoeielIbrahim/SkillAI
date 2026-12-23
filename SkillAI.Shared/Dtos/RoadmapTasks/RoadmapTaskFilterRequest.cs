namespace SkillAI.Shared.Dtos.RoadmapTasks
{
    public class RoadmapTaskFilterRequest
    {
        public string? Search { get; set; }
        public bool? IsFinished { get; set; }
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}
