using AssetManagement.DAL.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssetManagement.DAL.Data.DataSeeding
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] {ApplicationRoles.Admin, ApplicationRoles.Technician, ApplicationRoles.Requester })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            await CreateUserAsync(userManager, "admin@assets.com", "Yassin", "Admin", ApplicationRoles.Admin);
            await CreateUserAsync(userManager, "tech@assets.com", "Tasnim", "Technician", ApplicationRoles.Technician);
            await CreateUserAsync(userManager, "requester@assets.com", "Ramy", "Requester", ApplicationRoles.Requester);
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email, string firstName, string lastName, string role)
        {
            if (await userManager.FindByEmailAsync(email) is not null) return;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(user, "Pass@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
