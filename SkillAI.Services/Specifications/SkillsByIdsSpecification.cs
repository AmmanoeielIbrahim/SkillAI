using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class SkillsByIdsSpecification : BaseSpecification<Skill>
    {
        public SkillsByIdsSpecification(ICollection<Guid> skillIds)
            : base(s => skillIds.Contains(s.Id))
        {
        }
    }
}
