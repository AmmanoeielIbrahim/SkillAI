using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ProfileForRoadmapSpecification : BaseSpecification<Profile>
    {
        public ProfileForRoadmapSpecification(Guid userId)
            : base(p => p.UserId == userId)
        {
            AddIncluding(p => p.Career!);
        }
    }
}
