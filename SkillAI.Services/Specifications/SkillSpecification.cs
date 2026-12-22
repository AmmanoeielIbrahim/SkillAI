using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class SkillSpecification : BaseSpecification<Skill>
    {
        public SkillSpecification(string? search, Difficulty? difficulty = null)
            : base(BuildFilter(search, difficulty))
        {
        }

        public SkillSpecification(Guid id)
            : base(s => s.Id == id)
        {
            AddIncluding(s => s.Dependencies);
            AddIncluding(s => s.Resources);
        }

        public SkillSpecification(string? search, Difficulty? difficulty, int? pageNumber, int? pageSize)
            : base(BuildFilter(search, difficulty))
        {
            AddIncluding(s => s.Dependencies);
            AddIncluding(s => s.Resources);
            AddOrder(s => s.Name);
            ApplyPagenation(pageNumber, pageSize);
        }

        private static Expression<Func<Skill, bool>> BuildFilter(string? search, Difficulty? difficulty)
        {
            var hasSearch = !string.IsNullOrWhiteSpace(search);
            var term = hasSearch ? search!.Trim() : string.Empty;

            if (difficulty.HasValue && hasSearch)
                return s => s.Difficulty == difficulty.Value && s.Name.Contains(term);

            if (difficulty.HasValue)
                return s => s.Difficulty == difficulty.Value;

            if (hasSearch)
                return s => s.Name.Contains(term);

            return s => true;
        }
    }
}
