using DotnetTP.Models;
using Microsoft.AspNetCore.Identity;

namespace DotnetTP.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["Admin", "Customer"];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("IdentitySeeder");

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Could not seed Identity role '{role}'.");
            }
        }

        var email = configuration["IdentitySeed:AdminEmail"];
        var password = configuration["IdentitySeed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin account was not seeded because IdentitySeed credentials are not configured.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error =>
                    $"{error.Code}: {error.Description}"));
                throw new InvalidOperationException(
                    $"Could not seed the configured administrator account. Identity errors: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");
            if (!result.Succeeded)
                throw new InvalidOperationException("Could not assign the Admin role to the configured account.");
        }
    }
}
