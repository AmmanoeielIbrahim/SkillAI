using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class UserSkill
    {
        public SkillStatus Status { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public Profile UserProfile { get; set; } = default!;
        public Guid SkillId { get; set; }
        public Skill Skill { get; set; } = default!;

        #endregion Relations
    }
}