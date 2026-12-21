using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class GetAssessmentWithUserIdSpecification : BaseSpecification<AssessmentAttempt>
    {
        public GetAssessmentWithUserIdSpecification(Guid userId)
            : base(e => e.UserId == userId)
        {
        }
    }
}