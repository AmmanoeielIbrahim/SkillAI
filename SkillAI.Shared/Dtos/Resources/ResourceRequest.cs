using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Resources
{
    public record ResourceRequest
    {
        public string Title { get; init; } = string.Empty;
        public string Url { get; init; } = string.Empty;
        public Difficulty Difficulty { get; init; }
        public ResourceType Type { get; init; }
        public int? DurationMinutes { get; init; }
        public string Provider { get; init; } = string.Empty;
        public Guid SkillId { get; init; }
    }
}
