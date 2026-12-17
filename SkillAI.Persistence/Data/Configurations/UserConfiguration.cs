namespace SkillAI.Persistence.Data.Configurations
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(e => e.FirstName).HasMaxLength(30);
            builder.Property(e => e.LastName).HasMaxLength(30);
            builder.Property(e => e.PhoneNumber).HasMaxLength(15);
            builder.Property(e => e.AvatarUrl).HasMaxLength(300);
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        }
    }
}