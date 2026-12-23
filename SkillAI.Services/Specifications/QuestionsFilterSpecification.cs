using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Dtos.CareerAssessment.Questions;

namespace SkillAI.Services.Specifications
{
    internal class QuestionsFilterSpecification : BaseSpecification<Question>
    {
        public QuestionsFilterSpecification(FiltersQuestionCareerAssessmentRequest request)
            : base(e =>
                (string.IsNullOrWhiteSpace(request.Search) || e.Content.Contains(request.Search)) &&
                (!request.IsActive.HasValue || e.IsActive == request.IsActive.Value) &&
                (!request.SkillId.HasValue || e.SkillId == request.SkillId.Value))
        {
        }

        public QuestionsFilterSpecification(FiltersQuestionCareerAssessmentRequest request,
            bool applyPagination) : this(request)
        {
            ApplyPagenation(request.PageIndex, request.PageSize);
            AddIncluding(e => e.Answers);
            AddIncluding(e => e.Skill);
            AddOrderDesc(e => e.IsActive);
            AddThenByDesc(e => e.CreatedAt);
        }
    }
}
