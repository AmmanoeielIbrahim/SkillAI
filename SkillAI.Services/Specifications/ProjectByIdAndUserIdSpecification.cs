using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ProjectByIdAndUserIdSpecification : BaseSpecification<Project>
    {
        public ProjectByIdAndUserIdSpecification(Guid projectId, Guid userId)
            : base(p => p.Id == projectId && p.RoadmapTask.UserId == userId)
        {
            AddIncluding(p => p.RoadmapTask);
        }
    }
}
