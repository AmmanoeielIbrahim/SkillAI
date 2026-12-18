using SkillAI.Shared.Dtos.User;

namespace SkillAI.Shared.Validators.User
{
    public class ForgetPasswordRequestValidator : AbstractValidator<ForgetPasswordRequest>
    {
        public ForgetPasswordRequestValidator()
        {
            RuleFor(e => e.Email).NotNull().NotEmpty().EmailAddress().MaximumLength(200);
        }
    }
}