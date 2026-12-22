namespace SkillAI.Shared.Dtos.FavoriteTrack.Questions
{
    public class CreateAnswersFavoriteTrackRequest
    {
        public string Content { get; set; } = string.Empty;

        public ICollection<AnswersTrackWeightRequest> Weights { get; set; } = [];
    }
}