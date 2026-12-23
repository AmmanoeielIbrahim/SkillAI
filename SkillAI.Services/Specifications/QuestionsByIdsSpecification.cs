using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class QuestionsByIdsSpecification : BaseSpecification<Question>
    {
        public QuestionsByIdsSpecification(ICollection<Guid> questionIds)
            : base(q => questionIds.Contains(q.Id))
        {
        }
    }
}
