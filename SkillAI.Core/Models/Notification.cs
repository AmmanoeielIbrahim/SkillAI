namespace SkillAI.Core.Models
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }

        #region Relations

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        #endregion Relations
    }
}