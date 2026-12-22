using SkillAI.Core.Abstractions.Specifications;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class SkillsByIdsSpecification : BaseSpecification<Skill>
    {
        public SkillsByIdsSpecification(IEnumerable<Guid> ids)
            : base(BuildCriteria(ids))
        {
        }

        private static Expression<Func<Skill, bool>> BuildCriteria(IEnumerable<Guid> ids)
        {
            var idList = ids.ToList();
            return s => idList.Contains(s.Id);
        }
    }
}
