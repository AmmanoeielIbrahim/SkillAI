using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Dtos.RoadmapTasks;

namespace SkillAI.Services.Specifications
{
    internal class RoadmapTasksFilterSpecification : BaseSpecification<RoadmapTask>
    {
        public RoadmapTasksFilterSpecification(Guid userId, RoadmapTaskFilterRequest request)
            : base(t => t.UserId == userId &&
                (string.IsNullOrWhiteSpace(request.Search) || t.Title.Contains(request.Search)) &&
                (!request.IsFinished.HasValue || (request.IsFinished.Value ? t.FinishedAt != null : t.FinishedAt == null)))
        {
        }

        public RoadmapTasksFilterSpecification(Guid userId, RoadmapTaskFilterRequest request, bool applyPagination)
            : this(userId, request)
        {
            if (applyPagination)
                ApplyPagenation(request.PageIndex, request.PageSize);

            AddIncluding(t => t.Skills);
            AddOrderDesc(t => t.StartedAt);
        }
    }
}
