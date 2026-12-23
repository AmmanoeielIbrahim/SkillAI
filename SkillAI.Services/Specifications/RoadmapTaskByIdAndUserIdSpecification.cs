using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class RoadmapTaskByIdAndUserIdSpecification : BaseSpecification<RoadmapTask>
    {
        public RoadmapTaskByIdAndUserIdSpecification(Guid taskId, Guid userId)
            : base(t => t.Id == taskId && t.UserId == userId)
        {
            AddIncluding(t => t.Skills);
        }
    }
}
