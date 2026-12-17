namespace SkillAI.Core.Models
{
    public class Track
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        #region Relations

        public ICollection<Career> Careers { get; set; } = [];

        #endregion Relations
    }
}