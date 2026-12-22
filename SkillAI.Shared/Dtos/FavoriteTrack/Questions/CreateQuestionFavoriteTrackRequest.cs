namespace SkillAI.Shared.Dtos.FavoriteTrack.Questions
{
    public class CreateQuestionFavoriteTrackRequest
    {
        public string Content { get; set; } = string.Empty;

        public ICollection<CreateAnswersFavoriteTrackRequest> Options { get; set; } = [];
    }
}