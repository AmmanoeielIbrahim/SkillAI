namespace SkillAI.Shared.Dtos.FavoriteTrack.Questions
{
    public class UpdateQuestionFavoriteTrackRequest
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<UpdateAnswersFavoriteTrackRequest> Options { get; set; } = [];
    }

    public class UpdateAnswersFavoriteTrackRequest
    {
        public Guid? Id { get; set; }
        public string Content { get; set; } = string.Empty;

        public ICollection<AnswersTrackWeightRequest> Weights { get; set; } = [];
    }
}