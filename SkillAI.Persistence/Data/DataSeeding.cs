using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SkillAI.Shared.Setting;

namespace SkillAI.Persistence.Data
{
    internal class DataSeeding(ApplicationDbContext _dbContext, UserManager<User> _userManager,
        RoleManager<IdentityRole<Guid>> _roleManager, IOptions<Admin> _optionsAdmin)
    {
        private readonly List<string> roles = ["User", "Admin"];

        public async Task Seeding()
        {
            if (_dbContext.Database.GetPendingMigrations().Any())
                await _dbContext.Database.MigrateAsync();
            await SeedingRoles();
            await SeedingAdmin();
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
            User user = new()
            {
                BirthDate = new DateOnly(2000, 2, 1),
                Email = admin.Email,
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                PhoneNumber = admin.PhoneNumber,
                UserName = admin.UserName
            };
            await _userManager.CreateAsync(user, admin.Password);
            await _userManager.AddToRoleAsync(user, "Admin");
        }
    }
}