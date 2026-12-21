using SkillAI.Shared.Dtos.FavoriteTrack;

namespace SkillAI.Shared.Validators.FavoriteTrack
{
    public class FavoriteTrackValidator : AbstractValidator<FavoriteTrackTestRequest>
    {
        public FavoriteTrackValidator()
        {
            RuleFor(e => e.QuestionAndAnswer).Must(CheckData);
        }

        private static bool CheckData(IEnumerable<FavoriteQuestionAndAnswerRequest> requests)
            => requests != null && requests.Count() > 0;
    }
}