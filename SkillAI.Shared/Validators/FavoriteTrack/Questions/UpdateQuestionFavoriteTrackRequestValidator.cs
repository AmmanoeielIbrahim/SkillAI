using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.Shared.Validators.FavoriteTrack.Questions
{
    public class UpdateQuestionFavoriteTrackRequestValidator : AbstractValidator<UpdateQuestionFavoriteTrackRequest>
    {
        public UpdateQuestionFavoriteTrackRequestValidator()
        {
            RuleFor(e => e.Id)
                .NotEmpty().WithMessage("Question Id is required.");

            RuleFor(e => e.Content)
                .NotNull().NotEmpty()
                .MaximumLength(500).WithMessage("Question content must not exceed 500 characters.");

            RuleFor(e => e.Options)
                .NotNull().NotEmpty()
                .Must(CheckOptionsCount).WithMessage("Question must have at least 2 options.");

            RuleForEach(e => e.Options).ChildRules(option =>
            {
                option.RuleFor(o => o.Content)
                    .NotNull().NotEmpty()
                    .MaximumLength(200).WithMessage("Option content must not exceed 200 characters.");

                option.RuleFor(o => o.Weights)
                    .NotNull().NotEmpty().WithMessage("Each option must have at least one track weight.")
                    .Must(CheckUniqueTracks).WithMessage("Option weights cannot contain duplicate TrackIds.");

                option.RuleForEach(o => o.Weights).ChildRules(weight =>
                {
                    weight.RuleFor(w => w.TrackId)
                        .NotEmpty().WithMessage("TrackId is required.");

                    weight.RuleFor(w => w.Points)
                       .GreaterThan(0).WithMessage("Points must be greater than 0.")
                       .LessThan(10000).WithMessage("Points must be less than 10000.");
                });
            });
        }

        private static bool CheckOptionsCount(ICollection<UpdateAnswersFavoriteTrackRequest> options)
            => options != null && options.Count >= 2;

        private static bool CheckUniqueTracks(ICollection<AnswersTrackWeightRequest> weights)
            => weights == null || weights.Select(w => w.TrackId).Distinct().Count() == weights.Count;
    }
}