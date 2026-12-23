using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ActiveRoadmapTaskByUserIdSpecification : BaseSpecification<RoadmapTask>
    {
        public ActiveRoadmapTaskByUserIdSpecification(Guid userId)
            : base(t => t.UserId == userId && t.FinishedAt == null)
        {
        }
    }
}
