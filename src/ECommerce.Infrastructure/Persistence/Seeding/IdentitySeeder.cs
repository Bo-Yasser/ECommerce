using ECommerce.Domain.Constants;
using ECommerce.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Infrastructure.Persistence.Seeding;

public class IdentitySeeder(
    RoleManager<ApplicationRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IConfiguration config)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedSuperAdminAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken ct)
    {
        foreach (var roleName in Roles.All)
        {
            if (await roleManager.Roles.AnyAsync(role => role.Name == roleName,ct))
                continue;

            var roleResult = await roleManager.CreateAsync(
                new ApplicationRole(roleName)
                {
                    Description = $"{roleName} System Role"
                });

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException($"Failed to create role '{roleName}': {errors}");
            }
        }
    }

    private async Task SeedSuperAdminAsync(CancellationToken ct)
    {
        var section = config.GetSection("Seed:SuperAdmin");

        var superAdminEmail = section["Email"];
        var superAdminPassword = section["Password"];
        var displayName = section["DisplayName"] ?? "Super Admin";

        if (string.IsNullOrWhiteSpace(superAdminEmail) ||
            string.IsNullOrWhiteSpace(superAdminPassword))
        {
            throw new InvalidOperationException("Seed:SuperAdmin:Email and Seed:SuperAdmin:Password are required.");
        }

        var user = await userManager.Users.SingleOrDefaultAsync(u => u.Email == superAdminEmail, ct);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = superAdminEmail,
                Email = superAdminEmail,
                EmailConfirmed = true,
                DisplayName = displayName
            };

            var createResult =await userManager.CreateAsync(user, superAdminPassword);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException($"Failed to create SuperAdmin '{superAdminEmail}': {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, Roles.SuperAdmin))
        {
            var roleResult = await userManager.AddToRoleAsync(user, Roles.SuperAdmin);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException($"Failed to assign SuperAdmin role to '{superAdminEmail}': {errors}");
            }
        }
    }
}