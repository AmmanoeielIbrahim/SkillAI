using SkillAI.Core.Abstractions.Specifications;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SkillAI.Services.Specifications
{
    public class ResourceSpecification : BaseSpecification<Resource>
    {
        public ResourceSpecification(
            Guid skillId,
            string? search,
            Difficulty? difficulty,
            ResourceType? type)
            : base(BuildFilter(skillId, search, difficulty, type))
        {
        }

        public ResourceSpecification(Guid id)
            : base(r => r.Id == id)
        {
            AddIncluding(r => r.Skill);
        }

        public ResourceSpecification(
            Guid skillId,
            string? search,
            Difficulty? difficulty,
            ResourceType? type,
            int? pageNumber,
            int? pageSize)
            : base(BuildFilter(skillId, search, difficulty, type))
        {
            AddOrder(r => r.Title);
            ApplyPagenation(pageNumber, pageSize);
        }

        private static Expression<Func<Resource, bool>> BuildFilter(
            Guid skillId,
            string? search,
            Difficulty? difficulty,
            ResourceType? type)
        {
            var hasDifficulty = difficulty.HasValue;
            var difficultyValue = difficulty.GetValueOrDefault();

            var hasType = type.HasValue;
            var typeValue = type.GetValueOrDefault();

            var hasSearch = !string.IsNullOrWhiteSpace(search);
            var term = hasSearch ? search!.Trim() : string.Empty;

            return r =>
                r.SkillId == skillId &&
                (!hasDifficulty || r.Difficulty == difficultyValue) &&
                (!hasType || r.Type == typeValue) &&
                (!hasSearch || r.Title.Contains(term) || r.Provider.Contains(term));
        }
    }
}
