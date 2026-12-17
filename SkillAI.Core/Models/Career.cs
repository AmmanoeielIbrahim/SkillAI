namespace SkillAI.Core.Models
{
    public class Career
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        #region Relations

        public Guid TrackId { get; set; }
        public Track Track { get; set; } = default!;
        public ICollection<CareerSkill> Skills { get; set; } = [];

        #endregion Relations
    }
}