using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MiniERP.Models;

namespace MiniERP.Infrastructure
{
    public static class SeedData
    {
        private static readonly string[] Roles = { "Admin", "Manager", "HR", "Warehouse", "Sales", "Employee" };

        public static async Task EnsureSeeded(IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();
            var config = services.GetRequiredService<IConfiguration>();

            // Ensure roles
            foreach (var role in Roles)
                if (!await roleMgr.RoleExistsAsync(role))
                    _ = await roleMgr.CreateAsync(new IdentityRole(role));

            var adminEmail = config["Admin:Email"];
            var adminPassword = config["Admin:Password"];
            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                throw new InvalidOperationException("Admin:Email/Admin:Password must be configured.");

            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    IsActive = true,
                    FirstName = "System",
                    LastName = "Admin"
                };
                var createResult = await userMgr.CreateAsync(admin, adminPassword);
                if (!createResult.Succeeded)
                    throw new Exception("Failed to create admin user: " +
                        string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }

            var current = await userMgr.GetRolesAsync(admin);
            var missing = Roles.Except(current).ToArray();
            if (missing.Length > 0)
                await userMgr.AddToRolesAsync(admin, missing);
        }
    }
}
