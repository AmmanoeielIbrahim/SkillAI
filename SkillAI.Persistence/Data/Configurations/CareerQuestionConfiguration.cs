namespace SkillAI.Persistence.Data.Configurations
{
    internal class CareerQuestionConfiguration : IEntityTypeConfiguration<CareerQuestion>
    {
        public void Configure(EntityTypeBuilder<CareerQuestion> builder)
        {
            builder.Property(e => e.Content).HasMaxLength(500);
            builder.Property(e => e.IsActive).HasDefaultValue(true);

            builder.HasMany(e => e.Options)
                .WithOne(e => e.CareerQuestion)
                .HasForeignKey(e => e.CareerQuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
