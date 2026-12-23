using SkillAI.Shared.Dtos.Student;

namespace SkillAI.Shared.Validators.Student
{
    public class StandingFilterRequestValidator : AbstractValidator<StandingFilterRequest>
    {
        public StandingFilterRequestValidator()
        {
            RuleFor(e => e.SortBy)
                .IsInEnum().WithMessage("Invalid SortBy value.");

            RuleFor(e => e.Level)
                .IsInEnum().When(e => e.Level.HasValue)
                .WithMessage("Invalid Level value.");

            RuleFor(e => e.PageIndex)
                .GreaterThanOrEqualTo(1).When(e => e.PageIndex.HasValue);

            RuleFor(e => e.PageSize)
                .InclusiveBetween(1, 10).When(e => e.PageSize.HasValue);
        }
    }
}
