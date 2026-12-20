namespace SkillAI.Persistence.Data.Configurations
{
    internal class RecommendedTrackConfiguration : IEntityTypeConfiguration<RecommendedTrack>
    {
        public void Configure(EntityTypeBuilder<RecommendedTrack> builder)
        {
            builder.HasKey(e => new { e.AssessmentAttemptId, e.TrackId });
            builder.Property(e => e.MatchPercentage).HasPrecision(5, 2);

            builder.HasOne(e => e.AssessmentAttempt)
                .WithMany(e => e.RecommendedTracks)
                .HasForeignKey(e => e.AssessmentAttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Track)
                .WithMany()
                .HasForeignKey(e => e.TrackId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
