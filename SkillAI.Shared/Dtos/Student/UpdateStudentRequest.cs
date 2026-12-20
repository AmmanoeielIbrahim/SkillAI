namespace SkillAI.Shared.Dtos.Student
{
    public record UpdateStudentRequest
    {
        public int DailyMinutes { get; init; }
    }
}