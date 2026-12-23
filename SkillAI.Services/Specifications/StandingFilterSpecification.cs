using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Dtos.Student;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Specifications
{
    internal class StandingFilterSpecification : BaseSpecification<Profile>
    {
        public StandingFilterSpecification(StandingFilterRequest request)
            : base(p =>
                (!request.CareerId.HasValue || p.CareerId == request.CareerId.Value) &&
                (!request.TrackId.HasValue || (p.Career != null && p.Career.TrackId == request.TrackId.Value)) &&
                (!request.Level.HasValue || p.Level == request.Level.Value))
        {
        }

        public StandingFilterSpecification(StandingFilterRequest request, bool applyPagination)
            : this(request)
        {
            if (applyPagination)
                ApplyPagenation(request.PageIndex, request.PageSize);

            AddIncluding(p => p.User);
            AddIncluding(p => p.Career!);
            AddIncluding(p => p.Career!.Track);

            if (request.SortBy == StandingSortBy.Level)
            {
                AddOrderDesc(p => p.Level);
                AddThenByDesc(p => p.XP);
            }
            else
            {
                AddOrderDesc(p => p.XP);
                AddThenByDesc(p => p.Level);
            }
        }
    }
}
