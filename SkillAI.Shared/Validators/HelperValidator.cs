global using FluentValidation;

namespace SkillAI.Shared.Validators
{
    internal static class HelperValidator
    {
        public static bool HasLowercase(string password) => password.Any(char.IsAsciiLetterLower);

        public static bool HasUppercase(string password) => password.Any(char.IsAsciiLetterUpper);

        public static bool HasDigit(string password) => password.Any(char.IsAsciiDigit);

        public static bool HasSpecialCharacter(string password) => password.Any(c => !char.IsAsciiLetterOrDigit(c));
    }
}