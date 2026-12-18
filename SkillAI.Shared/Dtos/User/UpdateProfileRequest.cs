namespace SkillAI.Shared.Dtos.User
{
    public record UpdateProfileRequest(string FirstName, string LastName, DateOnly BirthDate);
}