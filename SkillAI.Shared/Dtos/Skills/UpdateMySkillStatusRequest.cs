using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Skills
{
    public record UpdateMySkillStatusRequest
    {
        public SkillStatus Status { get; init; }
    }
}
