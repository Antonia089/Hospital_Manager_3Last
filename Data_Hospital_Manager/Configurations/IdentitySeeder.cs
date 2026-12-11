using Data_Hospital_Manager.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Hospital_Manager.Configurations
{
    public class IdentitySeeder
    {
        public const string AdminUserName = "admin";

        private static readonly string[] Roles = ["Admin", "Doctor", "Patient"];

        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            foreach (var roleName in Roles)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                EnsureSucceeded(result, $"създаването на ролята '{roleName}'");
            }
        }

        public static async Task SeedAdminAsync(UserManager<User> userManager, string password)
        {
            var admin = await userManager.FindByNameAsync(AdminUserName);
            if (admin is null)
            {
                admin = new User
                {
                    UserName = AdminUserName,
                    Email = "admin@hospital.local",
                    FirstName = "Admin",
                    LastName = "Admin"
                };

                var createResult = await userManager.CreateAsync(admin, password);
                EnsureSucceeded(createResult, "създаването на администраторския акаунт");
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
                EnsureSucceeded(roleResult, "присвояването на роля Admin");
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (result.Succeeded)
            {
                return;
            }

            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Грешка при {operation}: {errors}");
        }
    }
}
