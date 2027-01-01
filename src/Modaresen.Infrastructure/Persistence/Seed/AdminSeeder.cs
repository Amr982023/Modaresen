using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Seed;

/// <summary>
/// Creates the first dashboard account from configuration, so the admin password is never
/// written into the repository. Setting Admin:ResetPassword=true rotates it on next start.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(
        ModaresenDbContext context,
        IConfiguration configuration,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var normalized = email.Trim().ToLowerInvariant();
        var existing = await context.AdminUsers.FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);

        if (existing is null)
        {
            context.AdminUsers.Add(AdminUser.Create(
                normalized,
                passwordHasher.Hash(password),
                configuration["Admin:DisplayName"] ?? "مدير المنصة"));
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        if (string.Equals(configuration["Admin:ResetPassword"], "true", StringComparison.OrdinalIgnoreCase))
        {
            existing.ChangePassword(passwordHasher.Hash(password));
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
