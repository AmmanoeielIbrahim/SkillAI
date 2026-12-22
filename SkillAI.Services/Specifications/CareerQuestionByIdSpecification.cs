using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class CareerQuestionByIdSpecification : BaseSpecification<CareerQuestion>
    {
        public CareerQuestionByIdSpecification(Guid questionId, bool withIncluding = true)
            : base(e => e.Id == questionId)
        {
            if (withIncluding)
                AddIncluding(e => e.Options);
        }
    }
}