namespace SkillAI.Shared.Dtos.FavoriteTrack
{
    public record FavoriteTrackTestAnswersResponse
    {
        public Guid Id { get; init; }
        public string Content { get; init; } = string.Empty;
    }
}