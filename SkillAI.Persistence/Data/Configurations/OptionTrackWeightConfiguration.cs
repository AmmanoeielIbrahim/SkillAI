namespace SkillAI.Persistence.Data.Configurations
{
    internal class OptionTrackWeightConfiguration : IEntityTypeConfiguration<OptionTrackWeight>
    {
        public void Configure(EntityTypeBuilder<OptionTrackWeight> builder)
        {
            builder.HasKey(e => new { e.QuestionOptionId, e.TrackId });

            builder.HasOne(e => e.QuestionOption)
                .WithMany(e => e.TrackWeights)
                .HasForeignKey(e => e.QuestionOptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Track)
                .WithMany()
                .HasForeignKey(e => e.TrackId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
