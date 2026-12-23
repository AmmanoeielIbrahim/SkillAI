namespace SkillAI.Shared.Dtos.FavoriteTrack.Questions
{
    public class GenerateTrackQuestionsRequest
    {
        public int QuestionsCount { get; set; } = 5;
    }

    public class GenerateTrackQuestionsResultResponse
    {
        public int CreatedCount { get; set; }
        public ICollection<Guid> QuestionIds { get; set; } = [];
    }
}
