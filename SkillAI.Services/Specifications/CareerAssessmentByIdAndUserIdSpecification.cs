using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class CareerAssessmentByIdAndUserIdSpecification : BaseSpecification<Assessment>
    {
        public CareerAssessmentByIdAndUserIdSpecification(Guid assessmentId, Guid userId)
            : base(e => e.Id == assessmentId && e.UserId == userId)
        {
        }
    }
}
