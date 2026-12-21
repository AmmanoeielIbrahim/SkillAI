namespace SkillAI.Shared.Dtos.FavoriteTrack
{
    public record FavoriteTrackTestResponse
    {
        public DateTime StartedAt { get; init; }
        public ICollection<FavoriteTrackTestQuestionResponse> Questions { get; init; } = [];
    }
}