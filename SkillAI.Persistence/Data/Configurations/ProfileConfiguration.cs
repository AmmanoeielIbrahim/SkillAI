namespace SkillAI.Persistence.Data.Configurations
{
    internal class ProfileConfiguration : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            builder.HasKey(e => e.UserId);
            builder.Property(e => e.ProgressPercentage).HasPrecision(5, 2);
            builder.Property(e => e.Level).HasConversion<string>().HasMaxLength(30);
            builder.HasOne(e => e.User).WithOne(e => e.UserProfile).HasForeignKey<Profile>(e => e.UserId);
            builder.HasOne(e => e.Career).WithMany().OnDelete(DeleteBehavior.Restrict);
        }
    }
}