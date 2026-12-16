using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class Resource
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public Difficulty Difficulty { get; set; }
        public ResourceType Type { get; set; }
        public int? DurationMinutes { get; set; }
        public string Provider { get; set; } = string.Empty;

        #region Relations

        public Guid SkillId { get; set; }
        public Skill Skill { get; set; } = default!;

        #endregion Relations
    }
}