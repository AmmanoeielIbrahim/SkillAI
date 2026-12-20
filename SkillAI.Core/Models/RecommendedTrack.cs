namespace SkillAI.Core.Models
{
    public class RecommendedTrack
    {
        public int TotalPoints { get; set; }
        public decimal MatchPercentage { get; set; }

        #region Relations

        public Guid AssessmentAttemptId { get; set; }
        public AssessmentAttempt AssessmentAttempt { get; set; } = default!;

        public Guid TrackId { get; set; }
        public Track Track { get; set; } = default!;

        #endregion Relations
    }
}
