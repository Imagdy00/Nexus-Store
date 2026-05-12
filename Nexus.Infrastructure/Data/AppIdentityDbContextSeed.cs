using Microsoft.AspNetCore.Identity;
using Nexus.Domain.Entities;

namespace Nexus.Infrastructure.Data;

public class AppIdentityDbContextSeed
{
    public static async Task SeedUsersAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // 1. إنشاء الأدوار (Roles) لو مش موجودة
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("Member")); // اليوزر العادي
        }

        // 2. إنشاء مستخدم Admin افتراضي لو مفيش مستخدمين خالص
        if (!userManager.Users.Any())
        {
            var admin = new AppUser
            {
                DisplayName = "Admin User",
                Email = "admin@nexus.com",
                UserName = "admin@nexus.com",
            };

            await userManager.CreateAsync(admin, "Pa$$w0rd");
            await userManager.AddToRoleAsync(admin, "Admin"); // إعطاء صلاحية الأدمن

            var member = new AppUser
            {
                DisplayName = "Normal User",
                Email = "user@nexus.com",
                UserName = "user@nexus.com"
            };

            await userManager.CreateAsync(member, "Pa$$w0rd");
            await userManager.AddToRoleAsync(member, "Member");
        }
    }
}