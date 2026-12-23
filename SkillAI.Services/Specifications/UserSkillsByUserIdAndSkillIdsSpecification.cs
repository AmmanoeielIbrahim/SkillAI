using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class UserSkillsByUserIdAndSkillIdsSpecification : BaseSpecification<UserSkill>
    {
        public UserSkillsByUserIdAndSkillIdsSpecification(Guid userId, ICollection<Guid> skillIds)
            : base(us => us.UserId == userId && skillIds.Contains(us.SkillId))
        {
        }
    }
}
