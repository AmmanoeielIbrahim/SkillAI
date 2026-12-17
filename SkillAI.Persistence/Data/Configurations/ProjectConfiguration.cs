namespace SkillAI.Persistence.Data.Configurations
{
    internal class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.Property(e => e.Title).HasMaxLength(300);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.Requirements).HasMaxLength(300);
            builder.Property(e => e.SubmittedRepoUrl).HasMaxLength(300);
            builder.Property(e => e.AiComments).HasMaxLength(500);
            builder.Property(e => e.CodeQuality).HasPrecision(5, 2);
            builder.HasOne(e => e.RoadmapTask).WithOne().HasForeignKey<Project>(e => e.TaskId);
        }
    }
}