using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Tracks
{
    public record TrackResponse
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public int CareersCount { get; init; }
    }
}
