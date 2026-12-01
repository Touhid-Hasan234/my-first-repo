using Microsoft.AspNetCore.Identity;
using SmartRestaurentManagementSystem.Models;

namespace SmartRestaurentManagementSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        string[] roles = { "SuperAdmin", "Admin", "Manager", "Staff" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = roleName, Description = $"{roleName} system role" });
            }
        }

        if (!context.Companies.Any())
        {
            context.Companies.Add(new Company { Name = "Chattogram Royal Dine", Address = "GEC Circle, Chattogram", Phone = "01811000000", Email = "info@royaldine.com" });
            await context.SaveChangesAsync();
        }

        var adminEmail = "admin@restaurant.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var defaultCompany = context.Companies.First();
            var adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "System Administrator", CompanyId = defaultCompany.Id, EmailConfirmed = true, IsActive = true };
            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded) await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
        }
    }
}