namespace SkillAI.Core.Models
{
    public class Assessment
    {
        public Guid Id { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int? TotalScore { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public Profile UserProfile { get; set; } = default!;
        public ICollection<Question> Questions { get; set; } = [];
        public ICollection<AssessmentAnswer> AssessmentAnswers { get; set; } = [];

        #endregion Relations
    }
}