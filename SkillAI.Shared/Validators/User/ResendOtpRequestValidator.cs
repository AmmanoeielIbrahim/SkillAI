using SkillAI.Shared.Dtos.User;

namespace SkillAI.Shared.Validators.User
{
    public class ResendOtpRequestValidator : AbstractValidator<ResendOtpRequest>
    {
        public ResendOtpRequestValidator()
        {
            RuleFor(e => e.Email).NotNull().NotEmpty().EmailAddress().MaximumLength(200);
        }
    }
}
