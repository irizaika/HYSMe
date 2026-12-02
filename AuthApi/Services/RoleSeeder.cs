using Microsoft.AspNetCore.Identity;
using Contracts.Enums;

namespace AuthApi.Services
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<
                RoleManager<IdentityRole>>();

            foreach (var role in Role.AllRoles)
            {
                if (await roleManager.RoleExistsAsync(role))
                    continue;

                var result = await roleManager.CreateAsync(new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create role {role}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description))
                    );
                }
            }
        }
    }
}
