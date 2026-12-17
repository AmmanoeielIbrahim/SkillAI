namespace SkillAI.Persistence.Data.Configurations
{
    internal class CareerSkillConfiguration : IEntityTypeConfiguration<CareerSkill>
    {
        public void Configure(EntityTypeBuilder<CareerSkill> builder)
        {
            builder.HasKey(e => new { e.CareerId, e.SkillId });
            builder.Property(e => e.RequiredLevel).HasConversion<string>().HasMaxLength(30);
            builder.HasOne(e => e.Skill).WithMany().OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Career).WithMany(e => e.Skills).OnDelete(DeleteBehavior.Restrict);
        }
    }
}