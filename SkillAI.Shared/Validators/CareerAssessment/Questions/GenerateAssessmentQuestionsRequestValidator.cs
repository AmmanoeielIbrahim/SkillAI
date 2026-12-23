using SkillAI.Shared.Dtos.CareerAssessment.Questions;

namespace SkillAI.Shared.Validators.CareerAssessment.Questions
{
    public class GenerateAssessmentQuestionsRequestValidator : AbstractValidator<GenerateAssessmentQuestionsRequest>
    {
        public GenerateAssessmentQuestionsRequestValidator()
        {
            RuleFor(e => e.SkillIds)
                .NotNull().NotEmpty().WithMessage("At least one SkillId is required.");

            RuleForEach(e => e.SkillIds)
                .NotEmpty().WithMessage("SkillId cannot be empty.");

            RuleFor(e => e.QuestionsPerSkill)
                .InclusiveBetween(1, 20).WithMessage("QuestionsPerSkill must be between 1 and 20.");
        }
    }
}
