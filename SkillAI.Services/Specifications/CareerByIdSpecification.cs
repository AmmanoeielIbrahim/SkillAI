using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    public class CareerByIdSpecification : BaseSpecification<Career>
    {
        public CareerByIdSpecification(Guid id) : base(c => c.Id == id)
        {
        }
    }
}