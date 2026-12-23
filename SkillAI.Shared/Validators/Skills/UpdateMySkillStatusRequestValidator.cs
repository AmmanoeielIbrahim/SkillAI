using SkillAI.Shared.Dtos.Skills;

namespace SkillAI.Shared.Validators.Skills
{
    public class UpdateMySkillStatusRequestValidator : AbstractValidator<UpdateMySkillStatusRequest>
    {
        public UpdateMySkillStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid skill status value.");
        }
    }
}