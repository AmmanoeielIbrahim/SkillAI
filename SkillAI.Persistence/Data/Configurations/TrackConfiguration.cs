namespace SkillAI.Persistence.Data.Configurations
{
    internal class TrackConfiguration : IEntityTypeConfiguration<Track>
    {
        public void Configure(EntityTypeBuilder<Track> builder)
        {
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.Title).HasMaxLength(300);
        }
    }
}