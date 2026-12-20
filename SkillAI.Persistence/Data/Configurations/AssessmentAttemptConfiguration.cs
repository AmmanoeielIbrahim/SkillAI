namespace SkillAI.Persistence.Data.Configurations
{
    internal class AssessmentAttemptConfiguration : IEntityTypeConfiguration<AssessmentAttempt>
    {
        public void Configure(EntityTypeBuilder<AssessmentAttempt> builder)
        {
            builder.Property(e => e.StartedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasOne(e => e.UserProfile)
                .WithOne(e => e.AssessmentAttempt)
                .HasForeignKey<AssessmentAttempt>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
