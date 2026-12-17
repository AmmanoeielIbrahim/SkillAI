namespace SkillAI.Persistence.Data.Configurations
{
    internal class ResourceConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.Property(e => e.Title).HasMaxLength(300);
            builder.Property(e => e.Provider).HasMaxLength(100);
            builder.Property(e => e.Difficulty).HasConversion<string>().HasMaxLength(30);
            builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(e => e.Url).HasMaxLength(300);
            builder.HasOne(e => e.Skill).WithMany(e => e.Resources);
        }
    }
}