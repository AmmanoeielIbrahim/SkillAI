using SkillAI.Shared.Dtos.Points;

namespace SkillAI.Shared.Validators.Points
{
    public class UpdatePointSettingRequestValidator : AbstractValidator<UpdatePointSettingRequest>
    {
        public UpdatePointSettingRequestValidator()
        {
            RuleFor(e => e.Points)
                .GreaterThanOrEqualTo(0).WithMessage("Points must be 0 or greater.")
                .LessThanOrEqualTo(100000).WithMessage("Points must not exceed 100000.");

            RuleFor(e => e.Description)
                .MaximumLength(300).When(e => e.Description is not null)
                .WithMessage("Description must not exceed 300 characters.");
        }
    }
}
