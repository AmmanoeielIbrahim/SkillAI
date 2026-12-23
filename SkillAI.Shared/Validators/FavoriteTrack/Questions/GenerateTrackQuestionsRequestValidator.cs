using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.Shared.Validators.FavoriteTrack.Questions
{
    public class GenerateTrackQuestionsRequestValidator : AbstractValidator<GenerateTrackQuestionsRequest>
    {
        public GenerateTrackQuestionsRequestValidator()
        {
            RuleFor(e => e.QuestionsCount)
                .InclusiveBetween(1, 20).WithMessage("QuestionsCount must be between 1 and 20.");
        }
    }
}
