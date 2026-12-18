using FluentValidation;
using SkillAI.Shared.Dtos.User;

namespace SkillAI.Shared.Validators.User
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(e => e.FirstName).NotNull().NotEmpty().MinimumLength(2).MaximumLength(30);
            RuleFor(e => e.LastName).NotNull().NotEmpty().MinimumLength(2).MaximumLength(30);
            RuleFor(e => e.UserName).NotNull().NotEmpty().MinimumLength(2).MaximumLength(30);
            RuleFor(e => e.Email).NotNull().NotEmpty().EmailAddress().MaximumLength(300);
            RuleFor(e => e.PhoneNumber).NotNull().NotEmpty().Matches(@"^01[0125][0-9]{8}$")
               .WithMessage("Invalid Egyptian phone number.");

            RuleFor(e => e.BirthDate).Must(IsOlderThen12)
                .WithMessage("He cannot create an account unless he is over 12 years old.");

            RuleFor(e => e.Password).NotNull().NotEmpty().Equal(e => e.PasswordConfirm)
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
            .Must(HelperValidator.HasLowercase).WithMessage("Password must contain at least one lowercase letter (a-z).")
            .Must(HelperValidator.HasUppercase).WithMessage("Password must contain at least one uppercase letter (A-Z).")
            .Must(HelperValidator.HasDigit).WithMessage("Password must contain at least one digit (0-9).")
            .Must(HelperValidator.HasSpecialCharacter).WithMessage("Password must contain at least one special character (e.g. @, #, $, !).");
        }

        private bool IsOlderThen12(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - date.Year;
            return age >= 12;
        }
    }
}