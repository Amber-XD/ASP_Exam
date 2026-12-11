
using System.Security.Claims;
using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Bll.Service
{
    public class IdentitySeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<User> userManager)
    {
        public async Task SeedRolesAsync()
        {
            string[] roles = ["Admin", "Manager", "User", "Misha"];

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult =
                        await roleManager.CreateAsync(new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(string.Join(
                            "; ",
                            roleResult.Errors.Select(e => e.Description)
                        ));
                    }
                }
            }

            // 1. Адміністратор
            var admin = await userManager.FindByNameAsync("admin");

            if (admin == null)
            {
                admin = new User
                {
                    UserName = "admin",
                    Email = "admin@example.com",
                    DisplayName = "Administrator",
                    PhotoPath = ""
                };

                var createResult =
                    await userManager.CreateAsync(admin, "Admin123!");

                if (!createResult.Succeeded)
                {
                    throw new Exception(string.Join(
                        "; ",
                        createResult.Errors.Select(e => e.Description)
                    ));
                }
            }
            else
            {
                // Скидаємо пароль на Admin123!
                var token =
                    await userManager.GeneratePasswordResetTokenAsync(admin);

                var resetResult = await userManager.ResetPasswordAsync(
                    admin,
                    token,
                    "Admin123!"
                );

                if (!resetResult.Succeeded)
                {
                    throw new Exception(string.Join(
                        "; ",
                        resetResult.Errors.Select(e => e.Description)
                    ));
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 2. Менеджер із правом публікації
            var managerWithPerm =
                await userManager.FindByNameAsync("manager_pub");

            if (managerWithPerm == null)
            {
                managerWithPerm = new User
                {
                    UserName = "manager_pub",
                    Email = "manager_pub@example.com",
                    DisplayName = "Publisher Manager",
                    PhotoPath = ""
                };

                var result = await userManager.CreateAsync(
                    managerWithPerm,
                    "Manager123!"
                );

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(
                        managerWithPerm,
                        "Manager"
                    );

                    await userManager.AddClaimAsync(
                        managerWithPerm,
                        new Claim("permission", "movies.publish")
                    );
                }
            }

            // 3. Звичайний менеджер без права публікації
            var regularManager =
                await userManager.FindByNameAsync("manager");

            if (regularManager == null)
            {
                regularManager = new User
                {
                    UserName = "manager",
                    Email = "manager@example.com",
                    DisplayName = "Regular Manager",
                    PhotoPath = ""
                };

                var result = await userManager.CreateAsync(
                    regularManager,
                    "Manager123!"
                );

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(
                        regularManager,
                        "Manager"
                    );
                }
            }
        }
    }
}
