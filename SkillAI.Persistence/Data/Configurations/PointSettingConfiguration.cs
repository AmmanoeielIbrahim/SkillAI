namespace SkillAI.Persistence.Data.Configurations
{
    internal class PointSettingConfiguration : IEntityTypeConfiguration<PointSetting>
    {
        public void Configure(EntityTypeBuilder<PointSetting> builder)
        {
            builder.Property(e => e.Key).HasConversion<string>().HasMaxLength(60);
            builder.Property(e => e.Name).HasMaxLength(150);
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.Points).HasPrecision(10, 2);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.HasIndex(e => e.Key).IsUnique();
        }
    }
}