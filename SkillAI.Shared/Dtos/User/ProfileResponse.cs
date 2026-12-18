namespace SkillAI.Shared.Dtos.User
{
    public record ProfileResponse
    {
        public Guid Id { get; init; }
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string? Email { get; init; }
        public string PhoneNumber { get; init; } = string.Empty;
        public DateOnly BirthDate { get; init; }
        public string? PhotoUrl { get; init; }
    }
}