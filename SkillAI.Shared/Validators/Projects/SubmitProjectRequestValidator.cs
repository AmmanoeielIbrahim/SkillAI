using SkillAI.Shared.Dtos.Projects;

namespace SkillAI.Shared.Validators.Projects
{
    public class SubmitProjectRequestValidator : AbstractValidator<SubmitProjectRequest>
    {
        public SubmitProjectRequestValidator()
        {
            RuleFor(e => e.ProjectId)
                .NotEmpty().WithMessage("ProjectId is required.");

            RuleFor(e => e.RepoUrl)
                .NotEmpty().WithMessage("RepoUrl is required.")
                .MaximumLength(300).WithMessage("RepoUrl must not exceed 300 characters.")
                .Must(BeValidHttpUrl).WithMessage("RepoUrl must be a valid HTTP or HTTPS URL.");
        }

        private static bool BeValidHttpUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
