namespace SkillAI.Core.Models
{
    public class AssessmentAttempt
    {
        public Guid Id { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public Profile UserProfile { get; set; } = default!;

        public Guid? RecommendedTrackId { get; set; }
        public Track? RecommendedTrack { get; set; }

        public ICollection<CareerAssessmentAnswer> Answers { get; set; } = [];

        #endregion Relations
    }
}
