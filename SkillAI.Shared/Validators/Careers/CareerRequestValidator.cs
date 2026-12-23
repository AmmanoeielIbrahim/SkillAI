using SkillAI.Shared.Dtos.Careers;

namespace SkillAI.Shared.Validators.Careers
{
    public class CareerRequestValidator : AbstractValidator<CareerRequest>
    {
        public CareerRequestValidator()
        {
            RuleFor(e => e.Name)
                .NotEmpty().WithMessage("Career name is required.")
                .MaximumLength(100).WithMessage("Career name must not exceed 100 characters.");

            RuleFor(e => e.TrackId)
                .NotEmpty().WithMessage("Track is required.");
        }
    }
}