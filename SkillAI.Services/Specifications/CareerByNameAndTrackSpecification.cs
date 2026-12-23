using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    public class CareerByNameAndTrackSpecification : BaseSpecification<Career>
    {
        public CareerByNameAndTrackSpecification(string name, Guid trackId)
            : base(c => c.Name.ToLower() == name.Trim().ToLower() && c.TrackId == trackId)
        {
        }
    }
}