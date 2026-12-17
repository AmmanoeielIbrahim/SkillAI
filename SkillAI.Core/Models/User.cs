using Microsoft.AspNetCore.Identity;

namespace SkillAI.Core.Models
{
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string? AvatarUrl { get; set; }
        public DateOnly BirthDate { get; set; }
        public DateTime CreatedAt { get; set; }

        #region Relations

        public Profile? UserProfile { get; set; }
        public ICollection<Notification> Notifications { get; set; } = [];

        #endregion Relations
    }
}