using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.Shared.Validators.FavoriteTrack.Questions
{
    public class FiltersQuestionFavoriteTrackRequestValidator : AbstractValidator<FiltersQuestionFavoriteTrackRequest>
    {
        public FiltersQuestionFavoriteTrackRequestValidator()
        {
            RuleFor(e => e.Search)
                .MaximumLength(500).When(e => e.Search is not null);

            RuleFor(e => e.PageIndex)
                .GreaterThanOrEqualTo(1).When(e => e.PageIndex.HasValue);

            RuleFor(e => e.PageSize)
                .InclusiveBetween(1, 10).When(e => e.PageSize.HasValue);
        }
    }
}