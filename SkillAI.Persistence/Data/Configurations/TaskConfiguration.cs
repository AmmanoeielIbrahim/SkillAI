namespace SkillAI.Persistence.Data.Configurations
{
    internal class TaskConfiguration : IEntityTypeConfiguration<RoadmapTask>
    {
        public void Configure(EntityTypeBuilder<RoadmapTask> builder)
        {
            builder.Property(e => e.Title).HasMaxLength(300);
            builder.Property(e => e.StartedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.HasOne(e => e.UserProfile).WithMany(e => e.RoadmapTasks).HasForeignKey(e => e.UserId);
            builder.HasMany(e => e.Skills).WithMany();
        }
    }
}