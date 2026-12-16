namespace SkillAI.Core.Models
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime? ReadAt { get; set; }

        #region Relations

        public Guid UserID { get; set; }
        public User User { get; set; } = default!;

        #endregion Relations
    }
}