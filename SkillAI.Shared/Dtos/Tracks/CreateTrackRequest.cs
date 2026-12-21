using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Tracks
{
    public record CreateTrackRequest
    {
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
    }
}
