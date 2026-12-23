using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.Student
{
    public class StandingFilterRequest
    {
        public Guid? TrackId { get; set; }
        public Guid? CareerId { get; set; }
        public UserLevel? Level { get; set; }
        public StandingSortBy SortBy { get; set; } = StandingSortBy.XP;
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }

    public class StandingItemResponse
    {
        public int Rank { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public int XP { get; set; }
        public UserLevel Level { get; set; }
        public int StreakCount { get; set; }
        public int MaxStreak { get; set; }
        public Guid? CareerId { get; set; }
        public string? CareerName { get; set; }
        public Guid? TrackId { get; set; }
        public string? TrackTitle { get; set; }
    }
}
