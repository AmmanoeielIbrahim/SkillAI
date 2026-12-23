using SkillAI.Shared.Dtos.CareerAssessment;

namespace SkillAI.Shared.Validators.CareerAssessment
{
    public class CareerAssessmentSubmitRequestValidator : AbstractValidator<CareerAssessmentSubmitRequest>
    {
        public CareerAssessmentSubmitRequestValidator()
        {
            RuleFor(e => e.QuestionAndAnswer)
                .Must(requests => requests != null && requests.Any())
                .WithMessage("Answers list cannot be empty.");

            RuleForEach(e => e.QuestionAndAnswer).ChildRules(item =>
            {
                item.RuleFor(x => x.QuestionId).NotEmpty();
                item.RuleFor(x => x.AnswerId).NotEmpty();
            });
        }
    }
}