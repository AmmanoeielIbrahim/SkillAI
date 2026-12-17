namespace SkillAI.Persistence.Data.Configurations
{
    internal class UserSkillConfiguration : IEntityTypeConfiguration<UserSkill>
    {
        public void Configure(EntityTypeBuilder<UserSkill> builder)
        {
            builder.HasKey(e => new { e.UserId, e.SkillId });
            builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
            builder.HasOne(e => e.Skill).WithMany();
            builder.HasOne(e => e.UserProfile).WithMany(e => e.Skills).HasForeignKey(e => e.UserId);
        }
    }
}