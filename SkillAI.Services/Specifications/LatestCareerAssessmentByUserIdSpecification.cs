using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class LatestCareerAssessmentByUserIdSpecification : BaseSpecification<Assessment>
    {
        public LatestCareerAssessmentByUserIdSpecification(Guid userId)
            : base(e => e.UserId == userId)
        {
            AddOrderDesc(e => e.StartedAt!);
        }
    }
}
