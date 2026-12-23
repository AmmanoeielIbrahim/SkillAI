using SkillAI.Shared.Dtos.RoadmapTasks;

namespace SkillAI.Shared.Validators.RoadmapTasks
{
    public class RoadmapTaskFilterRequestValidator : AbstractValidator<RoadmapTaskFilterRequest>
    {
        public RoadmapTaskFilterRequestValidator()
        {
            RuleFor(e => e.Search)
                .MaximumLength(300).When(e => e.Search is not null);

            RuleFor(e => e.PageIndex)
                .GreaterThanOrEqualTo(1).When(e => e.PageIndex.HasValue);

            RuleFor(e => e.PageSize)
                .InclusiveBetween(1, 10).When(e => e.PageSize.HasValue);
        }
    }
}
