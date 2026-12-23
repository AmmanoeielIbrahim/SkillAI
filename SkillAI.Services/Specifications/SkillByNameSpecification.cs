using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    public class SkillByNameSpecification : BaseSpecification<Skill>
    {
        public SkillByNameSpecification(string name)
            : base(s => s.Name.ToLower() == name.Trim().ToLower())
        {
        }
    }
}