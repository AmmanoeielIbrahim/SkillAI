namespace SkillAI.Core.Models
{
    public class QuestionOption
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;

        #region Relations

        public Guid CareerQuestionId { get; set; }
        public CareerQuestion CareerQuestion { get; set; } = default!;

        public ICollection<OptionTrackWeight> TrackWeights { get; set; } = [];

        #endregion Relations
    }
}
