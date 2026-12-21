using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class OptionTrackWeightsByOptionIdsSpecification : BaseSpecification<OptionTrackWeight>
    {
        public OptionTrackWeightsByOptionIdsSpecification(ICollection<Guid> optionIds)
            : base(e => optionIds.Contains(e.QuestionOptionId))
        {
        }
    }
}
