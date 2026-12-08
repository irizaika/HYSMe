using Microsoft.AspNetCore.Identity;
using Contracts.Enums;
using AuthApi.Models;

namespace AuthApi.Services
{
    public static class InitialDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<
                RoleManager<IdentityRole>>();

            var userManager = services.GetRequiredService<
                UserManager<ApplicationUser>>();

            // Seed roles
            foreach (var role in Role.AllRoles)
            {
                if (await roleManager.RoleExistsAsync(role))
                    continue;

                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception(
                        $"Failed to create role {role}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            // Seed admin user
            var configuration = services.GetRequiredService<IConfiguration>();

            var adminEmail = configuration["AdminSeed:Email"];
            var adminPassword = configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin seed credentials are not configured.");
            }

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create admin user: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, Role.RoleAdmin))
            {
                var result = await userManager.AddToRoleAsync(
                    adminUser, Role.RoleAdmin);

                if (!result.Succeeded)
                {
                    throw new Exception("Failed to assign ADMIN role: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}