using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.Skills
{
    public record UpdateMySkillStatusRequest
    {
        public SkillStatus Status { get; init; }
    }
}