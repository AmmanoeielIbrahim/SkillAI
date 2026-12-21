namespace SkillAI.Shared.Dtos.FavoriteTrack
{
    public record RecommendedTrackItemResponse
    {
        public Guid TrackId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int TotalPoints { get; init; }
        public decimal MatchPercentage { get; init; }
    }
}
