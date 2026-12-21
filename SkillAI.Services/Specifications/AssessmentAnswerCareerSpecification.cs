using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class AssessmentAnswerCareerSpecification : BaseSpecification<CareerAssessmentAnswer>
    {
        public AssessmentAnswerCareerSpecification(Guid assessmentId, bool withIncluding = true)
            : base(e => e.AssessmentAttemptId == assessmentId)
        {
            if (withIncluding)
            {
                AddIncluding(e => e.CareerQuestion);
                AddIncluding(e => e.CareerQuestion.Options);
            }
        }
    }
}