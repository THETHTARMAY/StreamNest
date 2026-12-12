using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace StreamNest.Data;

/// <summary>
/// Runs once at start-up: applies migrations, creates the Admin and Viewer roles,
/// and creates demo accounts so the app can be shown straight away.
/// </summary>
public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string ViewerRole = "Viewer";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AdminRole, ViewerRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Demo accounts (change these passwords before any real use).
        await CreateUserAsync(userManager, "admin@streamnest.com", "Admin@123", "StreamNest Admin",
            new DateOnly(1995, 1, 1), planId: null, AdminRole);
        await CreateUserAsync(userManager, "viewer@streamnest.com", "Viewer@123", "Alex Tan",
            new DateOnly(2000, 5, 10), planId: 2, ViewerRole);
        // A 15-year-old viewer, used to show age-rating restrictions.
        await CreateUserAsync(userManager, "teen@streamnest.com", "Teen@1234", "Jamie Lim",
            DateOnly.FromDateTime(DateTime.Today).AddYears(-15), planId: 1, ViewerRole);
    }

    private static async Task CreateUserAsync(UserManager<ApplicationUser> userManager, string email, string password,
        string fullName, DateOnly dob, int? planId, string role)
    {
        if (await userManager.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            DateOfBirth = dob,
            PlanId = planId,
            SubscriptionStart = planId is null ? null : DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
        else
            throw new InvalidOperationException($"Could not create {email}: " +
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
