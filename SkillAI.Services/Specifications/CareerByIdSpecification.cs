using SkillAI.Core.Abstractions.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class CareerByIdSpecification : BaseSpecification<Career>
    {
        public CareerByIdSpecification(Guid id) : base(c => c.Id == id) { }
    }
}
