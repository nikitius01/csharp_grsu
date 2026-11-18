using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;

namespace WebLabs.Services;

public static class DbInitializer
{
    public const string AdminRole = "admin";

    public static async Task InitializeAsync(IServiceProvider services, bool seedDemoUsers)
    {
        await using var scope = services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await database.Database.MigrateAsync();
        if (!await roles.RoleExistsAsync(AdminRole))
            RequireSuccess(await roles.CreateAsync(new IdentityRole(AdminRole)));

        if (!seedDemoUsers) return;

        await EnsureUserAsync("user@mail.ru", "Обычный пользователь");
        var admin = await EnsureUserAsync("admin@mail.ru", "Администратор");
        if (!await users.IsInRoleAsync(admin, AdminRole))
            RequireSuccess(await users.AddToRoleAsync(admin, AdminRole));

        async Task<ApplicationUser> EnsureUserAsync(string email, string name)
        {
            var existing = await users.FindByEmailAsync(email);
            if (existing is not null) return existing;

            var user = new ApplicationUser { UserName = email, Email = email, DisplayName = name };
            RequireSuccess(await users.CreateAsync(user, "123456"));
            return user;
        }
    }

    private static void RequireSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}
