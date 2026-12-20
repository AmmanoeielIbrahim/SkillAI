using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SkillAI.Shared.Setting;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SkillAI.Persistence.Data
{
    public class DataSeeding(ApplicationDbContext _dbContext, UserManager<User> _userManager,
        RoleManager<IdentityRole<Guid>> _roleManager, IOptions<Admin> _optionsAdmin)
    {
        private readonly List<string> roles = ["User", "Admin"];

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public async Task Seeding(bool isDevelopment = false)
        {
            if (_dbContext.Database.GetPendingMigrations().Any())
                await _dbContext.Database.MigrateAsync();

            await SeedingRoles();
            await SeedingAdmin();

            if (isDevelopment)
                await SeedingDevelopmentDataAsync();
        }

        private async Task SeedingRoles()
        {
            foreach (var role in roles)
            {
                var result = await _roleManager.FindByNameAsync(role);
                if (result == null)
                    await _roleManager.CreateAsync(new(role));
            }
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedingAdmin()
        {
            var admin = _optionsAdmin.Value;
            if (string.IsNullOrWhiteSpace(admin.Email) || string.IsNullOrWhiteSpace(admin.Password))
                return;

            if (await _userManager.FindByEmailAsync(admin.Email) is not null)
                return;

            User user = new()
            {
                BirthDate = new DateOnly(2000, 2, 1),
                Email = admin.Email,
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                PhoneNumber = admin.PhoneNumber,
                UserName = admin.UserName,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, admin.Password);
            if (result.Succeeded)
                await _userManager.AddToRoleAsync(user, "Admin");
        }

        private async Task SeedingDevelopmentDataAsync()
        {
            await SeedEntityIfEmptyAsync(_dbContext.Tracks, "tracks.json");
            await SeedEntityIfEmptyAsync(_dbContext.Careers, "careers.json");
            await SeedEntityIfEmptyAsync(_dbContext.Skills, "skills.json");
            await SeedEntityIfEmptyAsync(_dbContext.SkillDependencies, "skill-dependencies.json");
            await SeedEntityIfEmptyAsync(_dbContext.Set<CareerSkill>(), "career-skills.json");
            await SeedEntityIfEmptyAsync(_dbContext.Resources, "resources.json");
            await SeedEntityIfEmptyAsync(_dbContext.Achievements, "achievements.json");

            await SeedUsersAsync();

            await SeedEntityIfEmptyAsync(_dbContext.Profiles, "profiles.json");
            await SeedEntityIfEmptyAsync(_dbContext.UserSkills, "user-skills.json");
            await SeedEntityIfEmptyAsync(_dbContext.UserAchievements, "user-achievements.json");
            await SeedEntityIfEmptyAsync(_dbContext.Assessments, "assessments.json");
            await SeedEntityIfEmptyAsync(_dbContext.Questions, "questions.json");
            await SeedEntityIfEmptyAsync(_dbContext.Answers, "answers.json");
            await SeedEntityIfEmptyAsync(_dbContext.CareerQuestions, "career-questions.json");
            await SeedEntityIfEmptyAsync(_dbContext.QuestionOptions, "question-options.json");
            await SeedEntityIfEmptyAsync(_dbContext.OptionTrackWeights, "option-track-weights.json");

            await SeedRoadmapTasksAsync();

            await SeedEntityIfEmptyAsync(_dbContext.Projects, "projects.json");
            await SeedEntityIfEmptyAsync(_dbContext.Notifications, "notifications.json");
        }

        private async Task SeedEntityIfEmptyAsync<TEntity>(DbSet<TEntity> dbSet, string fileName)
            where TEntity : class
        {
            if (await dbSet.AnyAsync())
                return;

            var items = await ReadSeedDataAsync<TEntity>(fileName);
            if (items.Count == 0)
                return;

            await dbSet.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedUsersAsync()
        {
            var seedUsers = await ReadSeedDataAsync<SeedUserDto>("users.json");
            foreach (var item in seedUsers)
            {
                if (await _userManager.FindByIdAsync(item.Id.ToString()) is not null ||
                    await _userManager.FindByEmailAsync(item.Email) is not null)
                    continue;

                var user = new User
                {
                    Id = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    UserName = item.UserName,
                    Email = item.Email,
                    PhoneNumber = item.PhoneNumber,
                    AvatarUrl = item.AvatarUrl,
                    BirthDate = item.BirthDate,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, item.Password);
                if (result.Succeeded)
                    await _userManager.AddToRoleAsync(user, "User");
            }
        }

        private async Task SeedRoadmapTasksAsync()
        {
            if (await _dbContext.Tasks.AnyAsync())
                return;

            var seedTasks = await ReadSeedDataAsync<SeedRoadmapTaskDto>("roadmap-tasks.json");
            if (seedTasks.Count == 0)
                return;

            var skillIds = seedTasks.SelectMany(t => t.SkillIds).Distinct().ToList();
            var skillsById = await _dbContext.Skills
                .Where(s => skillIds.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id);

            var tasks = seedTasks.Select(dto => new RoadmapTask
            {
                Id = dto.Id,
                Title = dto.Title,
                TotalWeeks = dto.TotalWeeks,
                StartedAt = dto.StartedAt,
                FinishedAt = dto.FinishedAt,
                UserId = dto.UserId,
                Skills = dto.SkillIds
                    .Where(skillsById.ContainsKey)
                    .Select(id => skillsById[id])
                    .ToList()
            }).ToList();

            await _dbContext.Tasks.AddRangeAsync(tasks);
            await _dbContext.SaveChangesAsync();
        }

        private static async Task<List<T>> ReadSeedDataAsync<T>(string fileName)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", fileName);
            if (!File.Exists(filePath))
                return [];

            await using var stream = File.OpenRead(filePath);
            return await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions) ?? [];
        }

        private sealed class SeedUserDto
        {
            public Guid Id { get; set; }
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string UserName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string? PhoneNumber { get; set; }
            public string? AvatarUrl { get; set; }
            public DateOnly BirthDate { get; set; }
            public string Password { get; set; } = string.Empty;
        }

        private sealed class SeedRoadmapTaskDto
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public int TotalWeeks { get; set; }
            public DateTime StartedAt { get; set; }
            public DateTime? FinishedAt { get; set; }
            public Guid UserId { get; set; }
            public List<Guid> SkillIds { get; set; } = [];
        }
    }
}