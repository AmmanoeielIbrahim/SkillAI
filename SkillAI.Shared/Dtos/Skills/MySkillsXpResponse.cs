using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Skills
{
    public record MySkillsXpResponse
    {
        public List<MySkillItemResponse> Skills { get; init; } = [];
        public int XpChange { get; init; }
        public int TotalXp { get; init; }
    }
}
