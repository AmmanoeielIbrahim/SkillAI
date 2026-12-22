using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Dtos.CareerAssessment;

namespace SkillAI.Services.Specifications
{
    internal class CareerAssessmentsFilterSpecification : BaseSpecification<Assessment>
    {
        public CareerAssessmentsFilterSpecification(Guid userId, CareerAssessmentFilterRequest request)
            : base(e => e.UserId == userId &&
                (!request.IsFinished.HasValue || (request.IsFinished.Value ? e.FinishedAt != null : e.FinishedAt == null)) &&
                (!request.MinScore.HasValue || (e.TotalScore.HasValue && e.TotalScore.Value >= request.MinScore.Value)) &&
                (!request.MaxScore.HasValue || (e.TotalScore.HasValue && e.TotalScore.Value <= request.MaxScore.Value)) &&
                (!request.FromDate.HasValue || (e.StartedAt.HasValue && e.StartedAt.Value >= request.FromDate.Value)) &&
                (!request.ToDate.HasValue || (e.StartedAt.HasValue && e.StartedAt.Value <= request.ToDate.Value)))
        {
        }

        public CareerAssessmentsFilterSpecification(Guid userId, CareerAssessmentFilterRequest request,
            bool applyPagination) : this(userId, request)
        {
            if (applyPagination)
                ApplyPagenation(request.PageIndex, request.PageSize);

            AddOrderDesc(e => e.StartedAt!);
        }
    }
}