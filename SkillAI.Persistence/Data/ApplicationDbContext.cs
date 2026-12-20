using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SkillAI.Persistence.Data.Configurations;

namespace SkillAI.Persistence.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<AssessmentAnswer> AssessmentAnswers { get; set; }
        public DbSet<AssessmentAttempt> AssessmentAttempts { get; set; }
        public DbSet<Career> Careers { get; set; }
        public DbSet<CareerAssessmentAnswer> CareerAssessmentAnswers { get; set; }
        public DbSet<CareerQuestion> CareerQuestions { get; set; }
        public DbSet<OptionTrackWeight> OptionTrackWeights { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<RecommendedTrack> RecommendedTracks { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<SkillDependency> SkillDependencies { get; set; }
        public DbSet<RoadmapTask> Tasks { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<UserAchievement> UserAchievements { get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ProfileConfiguration).Assembly);
        }
    }
}