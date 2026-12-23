using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.Resources
{
    public record ResourceResponse
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Url { get; init; } = string.Empty;
        public Difficulty Difficulty { get; init; }
        public ResourceType Type { get; init; }
        public int? DurationMinutes { get; init; }
        public string Provider { get; init; } = string.Empty;
        public Guid SkillId { get; init; }
        public string SkillName { get; init; } = string.Empty;
    }
}