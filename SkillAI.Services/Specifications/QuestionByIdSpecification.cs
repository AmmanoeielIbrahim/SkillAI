using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class QuestionByIdSpecification : BaseSpecification<Question>
    {
        public QuestionByIdSpecification(Guid questionId, bool withIncluding = true)
            : base(e => e.Id == questionId)
        {
            if (withIncluding)
            {
                AddIncluding(e => e.Answers);
                AddIncluding(e => e.Skill);
            }
        }
    }
}
