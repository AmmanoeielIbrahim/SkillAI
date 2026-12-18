using SkillAI.Shared.Dtos.User;

namespace SkillAI.Shared.Validators.User
{
    public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
    {
        public ResetPasswordRequestValidator()
        {
            RuleFor(e => e.Email).NotNull().NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(e => e.OTP).NotNull().NotEmpty().Length(6);
            RuleFor(e => e.NewPassword).NotNull().NotEmpty()
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
            .Must(HelperValidator.HasLowercase).WithMessage("Password must contain at least one lowercase letter (a-z).")
            .Must(HelperValidator.HasUppercase).WithMessage("Password must contain at least one uppercase letter (A-Z).")
            .Must(HelperValidator.HasDigit).WithMessage("Password must contain at least one digit (0-9).")
            .Must(HelperValidator.HasSpecialCharacter).WithMessage("Password must contain at least one special character (e.g. @, #, $, !).");
        }
    }
}