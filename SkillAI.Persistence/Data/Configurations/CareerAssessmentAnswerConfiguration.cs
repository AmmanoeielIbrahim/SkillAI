namespace SkillAI.Persistence.Data.Configurations
{
    internal class CareerAssessmentAnswerConfiguration : IEntityTypeConfiguration<CareerAssessmentAnswer>
    {
        public void Configure(EntityTypeBuilder<CareerAssessmentAnswer> builder)
        {
            builder.HasIndex(e => new { e.AssessmentAttemptId, e.CareerQuestionId }).IsUnique();

            builder.HasOne(e => e.AssessmentAttempt)
                .WithMany(e => e.Answers)
                .HasForeignKey(e => e.AssessmentAttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.CareerQuestion)
                .WithMany()
                .HasForeignKey(e => e.CareerQuestionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.QuestionOption)
                .WithMany()
                .HasForeignKey(e => e.QuestionOptionId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
