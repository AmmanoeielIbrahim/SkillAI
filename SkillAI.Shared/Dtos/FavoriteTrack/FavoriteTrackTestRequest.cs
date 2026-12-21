namespace SkillAI.Shared.Dtos.FavoriteTrack
{
    public class FavoriteTrackTestRequest
    {
        public IEnumerable<FavoriteQuestionAndAnswerRequest> QuestionAndAnswer { get; set; } = [];
    }
}