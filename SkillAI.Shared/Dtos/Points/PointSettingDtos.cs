using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.Points
{
    public class PointSettingResponse
    {
        public Guid Id { get; set; }
        public PointRuleKey Key { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Points { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UpdatePointSettingRequest
    {
        public string? Description { get; set; }
        public decimal Points { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
