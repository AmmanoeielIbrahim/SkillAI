using SkillAI.Shared.Dtos.Tracks;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Validators.Tracks
{
    public class UpdateTrackRequestValidator : AbstractValidator<UpdateTrackRequest>
    {
        public UpdateTrackRequestValidator()
        {
            RuleFor(e => e.Title)
                .NotEmpty().WithMessage("Track title is required.")
                .MaximumLength(100).WithMessage("Track title must not exceed 100 characters.");

            RuleFor(e => e.Description)
                .MaximumLength(500).WithMessage("Track description must not exceed 500 characters.");
        }
    }
}
