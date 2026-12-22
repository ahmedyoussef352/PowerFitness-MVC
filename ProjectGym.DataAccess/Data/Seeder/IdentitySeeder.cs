using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ProjectGym.DataAccess.Entities.Identity;

namespace ProjectGym.DataAccess.Data.Seeder
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration config)
        {
            // Seed roles
            await EnsureRoleExist(roleManager, IdentityRoleNames.SuperAdmin, "Super Admin");
            await EnsureRoleExist(roleManager, IdentityRoleNames.Admin, "Admin");
            await EnsureRoleExist(roleManager, IdentityRoleNames.User, "User");

            // Get super admin credentials from configuration
            var superAdminEmail = config["IdentitySeed:SuperAdminEmail"] ?? throw new InvalidOperationException();
            var superAdminPassword = config["IdentitySeed:SuperAdminPassword"] ?? throw new InvalidOperationException();

            // Get admin credentials from configuration
            var adminEmail = config["IdentitySeed:AdminEmail"] ?? throw new InvalidOperationException();
            var adminPassword = config["IdentitySeed:AdminPassword"] ?? throw new InvalidOperationException();

            var superAdmin = await EnsureUserCreated(userManager, superAdminEmail, superAdminPassword, IdentityRoleNames.SuperAdmin);
            var admin = await EnsureUserCreated(userManager, adminEmail, adminPassword, IdentityRoleNames.Admin);

            await AssignUserToRole(userManager, superAdmin!, IdentityRoleNames.SuperAdmin);
            await AssignUserToRole(userManager, admin!, IdentityRoleNames.Admin);
        }

        private static async Task AssignUserToRole(UserManager<ApplicationUser> userManager, ApplicationUser user, string roleName)
        {
            if (await userManager.IsInRoleAsync(user, roleName))
                return;

            var result = await userManager.AddToRoleAsync(user, roleName);
            if (!result.Succeeded)
                throw new Exception($"Failed to assign role {roleName}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        private static async Task<ApplicationUser?> EnsureUserCreated(UserManager<ApplicationUser> userManager, string email, string password, string fullName)
        {
            ApplicationUser? user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Failed to create user {email}");
            }

            return user;
        }

        private static async Task EnsureRoleExist(RoleManager<ApplicationRole> roleManager, string roleName, string displayName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(
                    new ApplicationRole
                    {
                        Name = roleName,
                        DisplayName = displayName,
                    });

                if (!result.Succeeded)
                    throw new Exception($"Failed to create role {roleName}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}
