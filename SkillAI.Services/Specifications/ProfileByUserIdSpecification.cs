using SkillAI.Core.Abstractions.Specifications;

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