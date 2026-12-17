namespace SkillAI.Core.Models
{
    public class UserAchievement
    {
        public DateTime EarnedAt { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public Profile UserProfile { get; set; } = default!;
        public Guid AchievementId { get; set; }
        public Achievement Achievement { get; set; } = default!;

        #endregion Relations
    }
}