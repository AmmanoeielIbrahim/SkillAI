using SkillAI.Shared.Dtos.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Shared.Validators.Resources
{
    public class ResourceRequestValidator : AbstractValidator<ResourceRequest>
    {
        public ResourceRequestValidator()
        {
            RuleFor(e => e.Title)
                .NotEmpty().WithMessage("Resource title is required.")
                .MaximumLength(150).WithMessage("Resource title must not exceed 150 characters.");

            RuleFor(e => e.Url)
                .NotEmpty().WithMessage("Resource URL is required.")
                .MaximumLength(500).WithMessage("Resource URL must not exceed 500 characters.")
                .Must(BeAValidUrl).When(e => !string.IsNullOrWhiteSpace(e.Url))
                .WithMessage("Resource URL must be a valid HTTP or HTTPS URL.");

            RuleFor(e => e.Difficulty)
                .IsInEnum().WithMessage("Invalid difficulty value.");

            RuleFor(e => e.Type)
                .IsInEnum().WithMessage("Invalid resource type value.");

            RuleFor(e => e.DurationMinutes)
                .GreaterThan(0).When(e => e.DurationMinutes.HasValue)
                .WithMessage("Duration minutes must be greater than 0.");

            RuleFor(e => e.Provider)
                .NotEmpty().WithMessage("Provider is required.")
                .MaximumLength(100).WithMessage("Provider must not exceed 100 characters.");

            RuleFor(e => e.SkillId)
                .NotEmpty().WithMessage("Skill is required.");
        }

        private static bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
