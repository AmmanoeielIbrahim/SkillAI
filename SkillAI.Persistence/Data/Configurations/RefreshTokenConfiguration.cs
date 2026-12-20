namespace SkillAI.Persistence.Data.Configurations
{
    internal class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(r => r.TokenHash).HasMaxLength(300);
            builder.HasOne<User>().WithOne().HasForeignKey<RefreshToken>(r => r.UserId);
            builder.HasIndex(e => e.TokenHash).IsUnique();
            builder.HasIndex(e => e.UserId).IsUnique();
        }
    }
}