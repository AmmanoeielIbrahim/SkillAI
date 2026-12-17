namespace SkillAI.Persistence.Data.Configurations
{
    internal class CareerConfiguration : IEntityTypeConfiguration<Career>
    {
        public void Configure(EntityTypeBuilder<Career> builder)
        {
            builder.Property(e => e.Name).HasMaxLength(100);
            builder.HasOne(e => e.Track).WithMany(e => e.Careers);
        }
    }
}