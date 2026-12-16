using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class CareerSkill
    {
        public UserLevel RequiredLevel { get; set; }

        #region Relations

        public Guid CareerId { get; set; }
        public Career Career { get; set; } = default!;
        public Guid AchievementId { get; set; }
        public Achievement Achievement { get; set; } = default!;

        #endregion Relations
    }
}