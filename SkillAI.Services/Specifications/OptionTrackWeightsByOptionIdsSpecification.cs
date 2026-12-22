using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class OptionTrackWeightsByOptionIdsSpecification : BaseSpecification<OptionTrackWeight>
    {
        public OptionTrackWeightsByOptionIdsSpecification(ICollection<Guid> optionIds, bool withIncluding = false)
            : base(e => optionIds.Contains(e.QuestionOptionId))
        {
            if (withIncluding)
                AddIncluding(e => e.Track);
        }
    }
}