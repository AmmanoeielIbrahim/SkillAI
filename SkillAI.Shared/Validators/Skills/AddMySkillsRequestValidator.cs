using SkillAI.Shared.Dtos.Skills;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Validators.Skills
{
    public class AddMySkillsRequestValidator : AbstractValidator<AddMySkillsRequest>
    {
        public AddMySkillsRequestValidator()
        {
            RuleFor(x => x.Skills)
                .NotEmpty().WithMessage("At least one skill is required.")
                .Must(skills => skills.Select(s => s.SkillId).Distinct().Count() == skills.Count)
                .When(x => x.Skills is { Count: > 0 })
                .WithMessage("Duplicate skills are not allowed in the same request.");

            RuleForEach(x => x.Skills).ChildRules(skill =>
            {
                skill.RuleFor(s => s.SkillId)
                    .NotEmpty().WithMessage("SkillId is required.");

                skill.RuleFor(s => s.Status)
                    .IsInEnum().WithMessage("Invalid skill status value.");
            });
        }
    }
}
