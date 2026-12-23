using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Dtos.Projects;

namespace SkillAI.Services.Specifications
{
    internal class ProjectsFilterSpecification : BaseSpecification<Project>
    {
        public ProjectsFilterSpecification(Guid userId, ProjectFilterRequest request)
            : base(p => p.RoadmapTask.UserId == userId &&
                (string.IsNullOrWhiteSpace(request.Search) || p.Title.Contains(request.Search) || p.Description.Contains(request.Search)) &&
                (!request.IsSubmitted.HasValue || (request.IsSubmitted.Value ? p.SubmittedAt != null : p.SubmittedAt == null)))
        {
        }

        public ProjectsFilterSpecification(Guid userId, ProjectFilterRequest request, bool applyPagination)
            : this(userId, request)
        {
            if (applyPagination)
                ApplyPagenation(request.PageIndex, request.PageSize);

            AddIncluding(p => p.RoadmapTask);
            AddOrderDesc(p => p.SubmittedAt!);
        }
    }
}
