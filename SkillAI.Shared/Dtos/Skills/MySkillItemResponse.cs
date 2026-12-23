using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.Skills
{
    public record MySkillItemResponse
    {
        public Guid SkillId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int GainPoints { get; init; }
        public Difficulty Difficulty { get; init; }
        public SkillStatus Status { get; init; }
    }
}