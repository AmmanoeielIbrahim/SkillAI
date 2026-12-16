namespace SkillAI.Core.Models
{
    public class Achievement
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}