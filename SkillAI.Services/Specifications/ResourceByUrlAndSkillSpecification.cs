using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    public class ResourceByUrlAndSkillSpecification : BaseSpecification<Resource>
    {
        public ResourceByUrlAndSkillSpecification(string url, Guid skillId)
            : base(r => r.Url.ToLower() == url.Trim().ToLower() && r.SkillId == skillId)
        {
        }
    }
}