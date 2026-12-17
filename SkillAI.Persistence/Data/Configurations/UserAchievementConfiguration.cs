namespace SkillAI.Persistence.Data.Configurations
{
    internal class UserAchievementConfiguration : IEntityTypeConfiguration<UserAchievement>
    {
        public void Configure(EntityTypeBuilder<UserAchievement> builder)
        {
            builder.HasKey(e => new { e.UserId, e.AchievementId });
            builder.Property(e => e.EarnedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.HasOne(e => e.Achievement).WithMany().OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.UserProfile).WithMany(e => e.Achievements).HasForeignKey(e => e.UserId);
        }
    }
}