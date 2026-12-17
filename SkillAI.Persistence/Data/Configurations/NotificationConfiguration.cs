namespace SkillAI.Persistence.Data.Configurations
{
    internal class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(e => e.Message).HasMaxLength(300);
            builder.HasOne(e => e.User).WithMany(e => e.Notifications);
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        }
    }
}