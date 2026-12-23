using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ProjectsByTaskIdsSpecification : BaseSpecification<Project>
    {
        public ProjectsByTaskIdsSpecification(ICollection<Guid> taskIds)
            : base(p => taskIds.Contains(p.TaskId))
        {
        }
    }
}
