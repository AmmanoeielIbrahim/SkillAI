using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class Skill
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int GainPoints { get; set; }
        public Difficulty Difficulty { get; set; }

        #region Relations

        public ICollection<SkillDependency> Dependencies { get; set; } = [];
        public ICollection<Resource> Resources { get; set; } = [];

        #endregion Relations
    }
}