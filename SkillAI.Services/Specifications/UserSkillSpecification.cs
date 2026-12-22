using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class UserSkillSpecification : BaseSpecification<UserSkill>
    {
        public UserSkillSpecification(Guid userId, SkillStatus status)
            : base(us => us.UserId == userId && us.Status == status)
        {
            AddIncluding(us => us.Skill);
            AddOrder(us => us.Skill.Name);
        }
        public UserSkillSpecification(Guid userId, Guid skillId)
            : base(us => us.UserId == userId && us.SkillId == skillId)
        {
            AddIncluding(us => us.Skill);
        }

        public UserSkillSpecification(Guid userId, IEnumerable<Guid> skillIds)
            : base(BuildByIdsCriteria(userId, skillIds))
        {
        }

        private static Expression<Func<UserSkill, bool>> BuildByIdsCriteria(
            Guid userId,
            IEnumerable<Guid> skillIds)
        {
            var idList = skillIds.ToList();
            return us => us.UserId == userId && idList.Contains(us.SkillId);
        }
    }
}
