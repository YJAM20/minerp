using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniERP.Infrastructure;
using MiniERP.Models;

namespace MiniERP;

public static class DevSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<Data.AppDbContext>();

        await db.Database.EnsureCreatedAsync();

        foreach (var r in new[] { Roles.Admin, Roles.Manager, Roles.User })
        {
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole(r));
        }

        // Dev admin creation requires env-provided password. No default.
        var adminEmail = Environment.GetEnvironmentVariable("DEV_ADMIN_EMAIL");
        var adminPassword = Environment.GetEnvironmentVariable("DEV_ADMIN_PASSWORD");

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var admin = await userMgr.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, IsActive = true };
                var r = await userMgr.CreateAsync(admin, adminPassword);
                if (r.Succeeded) await userMgr.AddToRoleAsync(admin, Roles.Admin);
            }
        }
    }
}
