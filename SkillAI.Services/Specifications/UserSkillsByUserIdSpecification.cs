using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class UserSkillsByUserIdSpecification : BaseSpecification<UserSkill>
    {
        public UserSkillsByUserIdSpecification(Guid userId)
            : base(e => e.UserId == userId)
        {
            AddIncluding(e => e.Skill);
        }
    }
}