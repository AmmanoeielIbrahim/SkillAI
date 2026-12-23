using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class PointSetting
    {
        public Guid Id { get; set; }
        public PointRuleKey Key { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Points { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}