using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class Profile
    {
        public int StreakCount { get; set; }
        public int MaxStreak { get; set; }
        public DateOnly? LastLogin { get; set; }
        public int DailyMinutes { get; set; }
        public int XP { get; set; }
        public decimal ProgressPercentage { get; set; }
        public UserLevel Level { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public Guid? CareerId { get; set; }
        public Career? Career { get; set; }
        public ICollection<RoadmapTask> RoadmapTasks { get; set; } = [];

        public ICollection<Assessment> Assessments { get; set; } = [];
        public AssessmentAttempt? AssessmentAttempt { get; set; }
        public ICollection<UserAchievement> Achievements { get; set; } = [];
        public ICollection<UserSkill> Skills { get; set; } = [];

        #endregion Relations
    }
}