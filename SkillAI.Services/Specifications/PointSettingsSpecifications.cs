using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class ActivePointSettingsSpecification : BaseSpecification<PointSetting>
    {
        public ActivePointSettingsSpecification()
            : base(p => p.IsActive)
        {
        }
    }

    internal class AllPointSettingsOrderedSpecification : BaseSpecification<PointSetting>
    {
        public AllPointSettingsOrderedSpecification()
            : base(p => true)
        {
            AddOrder(p => p.Key);
        }
    }
}
