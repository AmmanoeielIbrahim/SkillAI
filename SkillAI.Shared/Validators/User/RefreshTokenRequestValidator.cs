using SkillAI.Shared.Dtos.User;

namespace SkillAI.Shared.Validators.User
{
    internal class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(e => e.RefreshToken).NotNull().NotEmpty().MinimumLength(50).MaximumLength(100);
        }
    }
}