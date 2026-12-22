using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Skills
{
    public record SkillRequest
    {
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int GainPoints { get; init; }
        public Difficulty Difficulty { get; init; }
    }
}
