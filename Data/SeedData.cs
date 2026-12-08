using ExamBackend.Models;
using Microsoft.AspNetCore.Identity;

namespace ExamBackend.Data
{
    public static class SeedData
    {
        public const string AdminRoleName = "Admin";

        public static async Task EnsureRolesAndAdminAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            if (!await roleManager.RoleExistsAsync(AdminRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole(AdminRoleName));
            }

            var adminEmail = configuration["AdminSeed:Email"];
            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                var user = await userManager.FindByEmailAsync(adminEmail.Trim());
                if (user is not null && !await userManager.IsInRoleAsync(user, AdminRoleName))
                {
                    await userManager.AddToRoleAsync(user, AdminRoleName);
                }
            }
        }
    }
}