using GymMangmentSystem.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystem.Data_Seeding
{
    public static class IdentityDataSeeding
    {
        public const string SuperAdminRole = "SuperAdmin";
        public const string AdminRole = "Admin";
        public const string DefaultPasswordConfigKey = "SeedSettings:DefaultPassword";

        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ILogger logger)
        {
            var defaultPassword = configuration[DefaultPasswordConfigKey];
            foreach (var role in new[] { SuperAdminRole, AdminRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            await CreateUserAsync(userManager, logger, new ApplicationUser
            {
                FirstName = "Gym",
                LastName = "Admin",
                UserName = "GymAdmin",
                Email = "Admin@gym.com",
                PhoneNumber = "01000000000",
                EmailConfirmed = true
            }, SuperAdminRole, defaultPassword);

            await CreateUserAsync(userManager, logger, new ApplicationUser
            {
                FirstName = "Front",
                LastName = "Desk",
                UserName = "FrontDesk",
                Email = "desk@gym.com",
                PhoneNumber = "01100000000",
                EmailConfirmed = true
            }, AdminRole, defaultPassword);
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            ApplicationUser user,
            string role,
            string? password)
        {
            if (await userManager.FindByNameAsync(user.UserName!) is not null)
                return;

            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Skipping seed for user {User}: '{ConfigKey}' is not configured. Set it via user-secrets or environment variables.",
                    user.UserName, DefaultPasswordConfigKey);
                return;
            }

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                logger.LogError("Could not seed user {User}: {Errors}",
                    user.UserName, string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRoleAsync(user, role);
        }
    }
}
