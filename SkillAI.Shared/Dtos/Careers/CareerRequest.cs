using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Careers
{
    public record CareerRequest
    {
        public string Name { get; init; } = string.Empty;
        public Guid TrackId { get; init; }
    }
}
