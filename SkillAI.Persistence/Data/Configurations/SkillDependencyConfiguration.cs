namespace SkillAI.Persistence.Data.Configurations
{
    internal class SkillDependencyConfiguration : IEntityTypeConfiguration<SkillDependency>
    {
        public void Configure(EntityTypeBuilder<SkillDependency> builder)
        {
            builder.HasKey(e => new { e.SkillId, e.PrerequisiteSkillId });
        }
    }
}