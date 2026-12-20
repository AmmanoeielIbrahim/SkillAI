namespace SkillAI.Persistence.Data.Configurations
{
    internal class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
    {
        public void Configure(EntityTypeBuilder<QuestionOption> builder)
        {
            builder.Property(e => e.Content).HasMaxLength(200);
        }
    }
}
