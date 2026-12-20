namespace SkillAI.Persistence.Data.Configurations
{
    internal class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.Property(e => e.Content).HasMaxLength(500);
            builder.Property(e => e.ExplanationAnswer).HasMaxLength(500);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.HasOne(e => e.Skill).WithMany();
            builder.HasOne(e => e.Assessment).WithMany(e => e.Questions);
            builder.HasMany(e => e.Answers).WithOne(e => e.Question).HasForeignKey(e => e.QuestionId);
        }
    }
}