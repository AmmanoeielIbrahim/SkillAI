namespace SkillAI.Core.Models
{
    public class OptionTrackWeight
    {
        public int Points { get; set; }

        #region Relations

        public Guid QuestionOptionId { get; set; }
        public QuestionOption QuestionOption { get; set; } = default!;

        public Guid TrackId { get; set; }
        public Track Track { get; set; } = default!;

        #endregion Relations
    }
}
