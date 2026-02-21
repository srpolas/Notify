using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Notify.Domain.Entities;
using Notify.Domain.Enums;

namespace Notify.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedData(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        // Seed Roles
        string[] roleNames = { UserRole.User.ToString(), UserRole.Admin.ToString(), UserRole.SuperAdmin.ToString() };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Seed SuperAdmin User
        var adminEmail = "admin@notify.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new User
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System SuperAdmin",
                EmailConfirmed = true,
                Role = UserRole.SuperAdmin,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, UserRole.SuperAdmin.ToString());
            }
        }
    }
}
