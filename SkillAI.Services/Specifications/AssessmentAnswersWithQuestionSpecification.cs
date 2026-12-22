using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class AssessmentAnswersWithQuestionSpecification : BaseSpecification<AssessmentAnswer>
    {
        public AssessmentAnswersWithQuestionSpecification(Guid assessmentId)
            : base(e => e.AssessmentId == assessmentId)
        {
            AddIncluding(e => e.Question);
            AddIncluding(e => e.Question.Answers);
        }
    }
}
