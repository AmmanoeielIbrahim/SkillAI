namespace SkillAI.Shared.Dtos.FavoriteTrack
{
    public record ReComendtionsTracksResponse
    {
        public DateTime FinishedAt { get; init; }
        public int TotalPoints { get; init; }
        public ICollection<RecommendedTrackItemResponse> Tracks { get; init; } = [];
    }
}