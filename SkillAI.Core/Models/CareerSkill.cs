using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class CareerSkill
    {
        public UserLevel RequiredLevel { get; set; }

        #region Relations

        public Guid CareerId { get; set; }
        public Career Career { get; set; } = default!;
        public Guid SkillId { get; set; }
        public Skill Skill { get; set; } = default!;

        #endregion Relations
    }
}