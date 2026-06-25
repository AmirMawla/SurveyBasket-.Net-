using Microsoft.AspNetCore.Identity;
using SurveyBasket.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.DAL.Data;
public static class SeedData
{
    public static async Task Initialize(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await SeedRoles(userManager, roleManager);
        await SeedAdminUser(userManager, roleManager);
    }
    private static async Task SeedRoles(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            var adminRole = new IdentityRole { Name = "Admin", ConcurrencyStamp = Guid.NewGuid().ToString() };
            await roleManager.CreateAsync(adminRole);
        }
        else
        {
            var existingAdminRole = await roleManager.FindByNameAsync("Admin");
            if (existingAdminRole?.ConcurrencyStamp == null)
            {
                existingAdminRole!.ConcurrencyStamp = Guid.NewGuid().ToString();
                await roleManager.UpdateAsync(existingAdminRole);
            }
        }

    }

    private static async Task SeedAdminUser(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        var adminUserName = "admin";
        var adminUser = await userManager.FindByNameAsync(adminUserName);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminUserName,
                FirstName = adminUserName,
                LastName = adminUserName,
                Email = "admin@survey.com",
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            else
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine(error.Description);
                }
            }
        }
    }
}
