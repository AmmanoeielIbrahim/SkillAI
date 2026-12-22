using SkillAI.Shared.Dtos.Skills;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Validators.Skills
{
    public class SkillRequestValidator : AbstractValidator<SkillRequest>
    {
        public SkillRequestValidator()
        {
            RuleFor(e => e.Name)
                .NotEmpty().WithMessage("Skill name is required.")
                .MaximumLength(100).WithMessage("Skill name must not exceed 100 characters.");

            RuleFor(e => e.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(e => e.GainPoints)
                .GreaterThan(0).WithMessage("Gain points must be greater than 0.");

            RuleFor(e => e.Difficulty)
                .IsInEnum().WithMessage("Invalid difficulty value.");
        }
    }
}
