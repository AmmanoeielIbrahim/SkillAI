namespace SkillAI.Persistence.Data.Configurations
{
    internal class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
    {
        public void Configure(EntityTypeBuilder<Achievement> builder)
        {
            builder.Property(e => e.Title).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
        }
    }
}