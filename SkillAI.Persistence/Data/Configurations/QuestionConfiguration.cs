namespace SkillAI.Persistence.Data.Configurations
{
    internal class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.Property(e => e.Body).HasMaxLength(500);
            builder.Property(e => e.ChoiceA).HasMaxLength(100);
            builder.Property(e => e.ChoiceB).HasMaxLength(100);
            builder.Property(e => e.ChoiceC).HasMaxLength(100);
            builder.Property(e => e.ChoiceD).HasMaxLength(100);
            builder.Property(e => e.ExplanationAnswer).HasMaxLength(500);
            builder.Property(e => e.CorrectAnswer).HasConversion<string>().HasMaxLength(30);
            builder.HasOne(e => e.Skill).WithMany();
            builder.HasOne(e => e.Assessment).WithMany(e => e.Questions);
        }
    }
}