using SkillAI.Core.Models;
using System.Linq.Expressions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Core.Abstractions.Specifications
{
    public class TrackSpecification : BaseSpecification<Track>
    {
        public TrackSpecification(string? search) 
            : base(BuildFilter(search))
        {
                       
        }

        public TrackSpecification(Guid id)
           : base(t => t.Id == id)
        {
            AddIncluding(t => t.Careers);
        }

        public TrackSpecification(string? search, int? pageNumber, int? pageSize)
            : base(BuildFilter(search))
        {
            AddIncluding(t => t.Careers);
            AddOrder(t => t.Title);
            ApplyPagenation(pageNumber, pageSize);
        }

        private static Expression<Func<Track, bool>> BuildFilter(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return t => true;

            var term = search.Trim();
            return t => t.Title.Contains(term);
        }
    }
}
