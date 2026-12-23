namespace SkillAI.Persistence.Data.Configurations
{
    internal class SkillConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.Difficulty).HasConversion<string>().HasMaxLength(30);
            builder.Property(e => e.Name).HasMaxLength(100);
        }
    }
}