using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Dtos.Skills
{
    public record AddMySkillItemRequest
    {
        public Guid SkillId { get; init; }
        public SkillStatus Status { get; init; } = SkillStatus.InProgress;
    }

    public record AddMySkillsRequest
    {
        public List<AddMySkillItemRequest> Skills { get; init; } = [];
    }
}
