using SkillAI.Shared.Dtos.CareerAssessment;

namespace SkillAI.Shared.Validators.CareerAssessment
{
    public class CareerAssessmentFilterRequestValidator : AbstractValidator<CareerAssessmentFilterRequest>
    {
        public CareerAssessmentFilterRequestValidator()
        {
            RuleFor(e => e.PageIndex)
                .GreaterThanOrEqualTo(1).When(e => e.PageIndex.HasValue);

            RuleFor(e => e.PageSize)
                .InclusiveBetween(1, 10).When(e => e.PageSize.HasValue);

            RuleFor(e => e.MinScore)
                .GreaterThanOrEqualTo(0).When(e => e.MinScore.HasValue);

            RuleFor(e => e.MaxScore)
                .GreaterThanOrEqualTo(0).When(e => e.MaxScore.HasValue)
                .GreaterThanOrEqualTo(e => e.MinScore!.Value)
                .When(e => e.MinScore.HasValue && e.MaxScore.HasValue)
                .WithMessage("MaxScore must be greater than or equal to MinScore.");

            RuleFor(e => e.ToDate)
                .GreaterThanOrEqualTo(e => e.FromDate!.Value)
                .When(e => e.FromDate.HasValue && e.ToDate.HasValue)
                .WithMessage("ToDate must be greater than or equal to FromDate.");
        }
    }
}