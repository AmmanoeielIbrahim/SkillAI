namespace SkillAI.Shared.Dtos.FavoriteTrack
{
    public record FavoriteTrackTestQuestionResponse
    {
        public Guid Id { get; init; }
        public string Content { get; init; } = string.Empty;
        public Guid? UserAnswerId { get; init; }

        public ICollection<FavoriteTrackTestAnswersResponse> Answers { get; init; } = [];
    }
}