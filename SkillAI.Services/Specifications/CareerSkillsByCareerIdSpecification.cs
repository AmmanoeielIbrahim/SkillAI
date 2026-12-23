using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class CareerSkillsByCareerIdSpecification : BaseSpecification<CareerSkill>
    {
        public CareerSkillsByCareerIdSpecification(Guid careerId)
            : base(e => e.CareerId == careerId)
        {
            AddIncluding(e => e.Skill);
        }
    }
}