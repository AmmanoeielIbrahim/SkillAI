using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.Services.Specifications
{
    internal class CareerQuestionsFilterSpecification : BaseSpecification<CareerQuestion>
    {
        public CareerQuestionsFilterSpecification(FiltersQuestionFavoriteTrackRequest request)
            : base(e =>
                (string.IsNullOrWhiteSpace(request.Search) || e.Content.Contains(request.Search)) &&
                (!request.IsActive.HasValue || e.IsActive == request.IsActive.Value))
        {
        }

        public CareerQuestionsFilterSpecification(FiltersQuestionFavoriteTrackRequest request,
           bool applyPagination) : this(request)
        {
            ApplyPagenation(request.PageIndex, request.PageSize);
            AddIncluding(e => e.Options);
            AddOrderDesc(e => e.IsActive);
            AddThenByDesc(e => e.CreatedAt);
        }
    }
}