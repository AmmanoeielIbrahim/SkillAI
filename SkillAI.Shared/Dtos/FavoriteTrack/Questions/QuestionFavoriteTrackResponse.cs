namespace SkillAI.Shared.Dtos.FavoriteTrack.Questions
{
    public class QuestionFavoriteTrackResponse
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<OptionFavoriteTrackResponse> Options { get; set; } = [];
    }

    public class OptionFavoriteTrackResponse
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;

        public ICollection<OptionTrackWeightResponse> Weights { get; set; } = [];
    }

    public class OptionTrackWeightResponse
    {
        public Guid TrackId { get; set; }
        public string TrackTitle { get; set; } = string.Empty;
        public int Points { get; set; }
    }
}