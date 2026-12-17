namespace SkillAI.Persistence.Data.Configurations
{
    internal class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
    {
        public void Configure(EntityTypeBuilder<Assessment> builder)
        {
            builder.HasOne(e => e.UserProfile).WithMany(e => e.Assessments).HasForeignKey(e => e.UserId);
        }
    }
}