namespace SkillAI.Persistence.Data.Configurations
{
    internal class AnswerConfiguration : IEntityTypeConfiguration<Answer>
    {
        public void Configure(EntityTypeBuilder<Answer> builder)
        {
            builder.Property(e => e.Content).HasMaxLength(100);
        }
    }
}
