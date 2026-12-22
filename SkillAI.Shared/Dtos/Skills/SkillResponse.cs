using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Skills
{
    public record SkillResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int GainPoints { get; init; }
        public Difficulty Difficulty { get; init; }
        public int DependenciesCount { get; init; }
        public int ResourcesCount { get; init; }
    }
}
