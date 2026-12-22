using SkillAI.Core.Abstractions.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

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
