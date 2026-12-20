namespace SkillAI.Persistence.Data.Configurations
{
    internal class AssessmentAnswerConfiguration : IEntityTypeConfiguration<AssessmentAnswer>
    {
        public void Configure(EntityTypeBuilder<AssessmentAnswer> builder)
        {
            builder.HasOne(e => e.Assessment)
                .WithMany(e => e.AssessmentAnswers).HasForeignKey(e => e.AssessmentId);

            builder.HasOne(e => e.Question).WithMany()
                .HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.Answer).WithMany()
                .HasForeignKey(e => e.AnswerId).OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(e => new { e.AssessmentId, e.QuestionId }).IsUnique();
        }
    }
}