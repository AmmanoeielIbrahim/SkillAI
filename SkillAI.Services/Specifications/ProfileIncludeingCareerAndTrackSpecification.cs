using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ProfileIncludeingCareerAndTrackSpecification : BaseSpecification<Profile>
    {
        public ProfileIncludeingCareerAndTrackSpecification(Guid userId)
            : base(e => e.UserId == userId)
        {
            AddIncluding(e => e.Career!);
            AddIncluding(e => e.Career!.Track);
        }
    }
}