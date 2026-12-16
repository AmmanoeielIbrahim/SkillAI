namespace SkillAI.Core.Models
{
    public class Assessment
    {
        public Guid Id { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinshedAt { get; set; }
        public int? TotalScore { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        #endregion Relations
    }
}