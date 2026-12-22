using SkillAI.Core.Abstractions.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class ProfileByUserIdSpecification : BaseSpecification<Profile>
    {
        public ProfileByUserIdSpecification(Guid userId)
            : base(p => p.UserId == userId)
        {
        }
    }
}
