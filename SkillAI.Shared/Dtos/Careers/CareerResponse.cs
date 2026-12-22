using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Careers
{
    public record CareerResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public Guid TrackId { get; init; }
        public string TrackTitle { get; init; } = string.Empty;
        public int SkillsCount { get; init; }
    }
}
