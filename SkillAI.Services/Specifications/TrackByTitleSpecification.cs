using SkillAI.Core.Abstractions.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class TrackByTitleSpecification : BaseSpecification<Track>
    {
        public TrackByTitleSpecification(string title)
            : base(t => t.Title.ToLower() == title.Trim().ToLower())
        {   
        }
    }
}
