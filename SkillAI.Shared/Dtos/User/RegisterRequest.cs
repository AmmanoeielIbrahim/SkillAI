namespace SkillAI.Shared.Dtos.User
{
    public record RegisterRequest
    {
        public string Email { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string PasswordConfirm { get; init; } = string.Empty;
        public DateOnly BirthDate { get; init; }
    }
}