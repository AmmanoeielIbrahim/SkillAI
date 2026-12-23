namespace SkillAI.Shared.Dtos.AiDeveloper
{
    public class AiEvaluateProjectResponse
    {
        public decimal CodeQuality { get; set; }
        public string? AiComments { get; set; }
        public ICollection<Guid> SkillIds { get; set; } = [];
    }
}
