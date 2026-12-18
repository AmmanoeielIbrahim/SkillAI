using SkillAI.Shared.Dtos.User;

namespace SkillAI.Shared.Validators.User
{
    public class VerfiedAccountRequestValidator : AbstractValidator<VerfiedAccountRequest>
    {
        public VerfiedAccountRequestValidator()
        {
            RuleFor(e => e.Email).NotNull().NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(e => e.OTP).NotNull().NotEmpty().Length(6);
        }
    }
}