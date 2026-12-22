namespace SkillAI.Shared.Dtos.FavoriteTrack.Questions
{
    public class FiltersQuestionFavoriteTrackRequest
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}