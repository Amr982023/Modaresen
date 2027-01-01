using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Seed;

public static class AdminSeeder
{
	public static async Task SeedAsync(ModaresenDbContext context, IConfiguration configuration, IPasswordHasher passwordHasher, CancellationToken cancellationToken = default(CancellationToken))
	{
		string text = configuration["Admin:Email"];
		string password = configuration["Admin:Password"];
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(password))
		{
			string normalized = text.Trim().ToLowerInvariant();
			AdminUser adminUser = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<AdminUser>((IQueryable<AdminUser>)context.AdminUsers, (Expression<Func<AdminUser, bool>>)((AdminUser u) => u.Email == normalized), cancellationToken);
			if (adminUser == null)
			{
				context.AdminUsers.Add(AdminUser.Create(normalized, passwordHasher.Hash(password), configuration["Admin:DisplayName"] ?? "مدير المنصة"));
				await ((DbContext)context).SaveChangesAsync(cancellationToken);
			}
			else if (string.Equals(configuration["Admin:ResetPassword"], "true", StringComparison.OrdinalIgnoreCase))
			{
				adminUser.ChangePassword(passwordHasher.Hash(password));
				await ((DbContext)context).SaveChangesAsync(cancellationToken);
			}
		}
	}
}
