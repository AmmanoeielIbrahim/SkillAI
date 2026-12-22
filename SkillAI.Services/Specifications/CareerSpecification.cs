using SkillAI.Core.Abstractions.Specifications;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class CareerSpecification : BaseSpecification<Career>
    {
        public CareerSpecification(string? search, Guid? trackId = null)
            : base(BuildFilter(search, trackId))
        {
        }

        public CareerSpecification(Guid id)
            : base(c => c.Id == id)
        {
            AddIncluding(c => c.Track);
            AddIncluding(c => c.Skills);
        }
        public CareerSpecification(string? search, Guid? trackId, int? pageNumber, int? pageSize)
            : base(BuildFilter(search, trackId))
        {
            AddIncluding(c => c.Track);
            AddIncluding(c => c.Skills);
            AddOrder(c => c.Name);
            ApplyPagenation(pageNumber, pageSize);
        }

        private static Expression<Func<Career, bool>> BuildFilter(string? search, Guid? trackId)
        {
            var hasSearch = !string.IsNullOrWhiteSpace(search);
            var term = hasSearch ? search!.Trim() : string.Empty;

            if (trackId.HasValue && hasSearch)
                return c => c.TrackId == trackId.Value && c.Name.Contains(term);

            if (trackId.HasValue)
                return c => c.TrackId == trackId.Value;

            if (hasSearch)
                return c => c.Name.Contains(term);

            return c => true;
        }
    }
}
