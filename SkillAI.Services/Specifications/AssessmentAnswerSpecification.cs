using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class AssessmentAnswerSpecification : BaseSpecification<QuestionOption>
    {
        public AssessmentAnswerSpecification(IEnumerable<Guid> questionsID)
            : base(e => questionsID.Contains(e.CareerQuestionId))
        {
        }
    }
}