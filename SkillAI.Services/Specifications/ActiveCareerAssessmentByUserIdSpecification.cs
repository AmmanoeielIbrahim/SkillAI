using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ActiveCareerAssessmentByUserIdSpecification : BaseSpecification<Assessment>
    {
        public ActiveCareerAssessmentByUserIdSpecification(Guid userId)
            : base(e => e.UserId == userId && e.FinishedAt == null)
        {
        }
    }
}
