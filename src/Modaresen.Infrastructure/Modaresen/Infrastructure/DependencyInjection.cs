using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Infrastructure.Caching;
using Modaresen.Infrastructure.Email;
using Modaresen.Infrastructure.Persistence;
using Modaresen.Infrastructure.Security;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Modaresen.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
	{
		string connectionString = configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("ConnectionStrings:Default is missing");
		EntityFrameworkServiceCollectionExtensions.AddDbContext<ModaresenDbContext>(services, (Action<DbContextOptionsBuilder>)delegate(DbContextOptionsBuilder options)
		{
			NpgsqlDbContextOptionsBuilderExtensions.UseNpgsql(options, connectionString, (Action<NpgsqlDbContextOptionsBuilder>)null);
		}, ServiceLifetime.Scoped, ServiceLifetime.Scoped);
		services.AddScoped<IUnitOfWork, UnitOfWork>();
		services.AddSingleton<IPasswordHasher, PasswordHasher>();
		services.AddSingleton<IJwtTokenService, JwtTokenService>();
		services.AddSingleton(Options.Create(new SmtpOptions
		{
			Host = (configuration["Smtp:Host"] ?? string.Empty),
			Port = (int.TryParse(configuration["Smtp:Port"], out var result) ? result : 587),
			Username = (configuration["Smtp:Username"] ?? string.Empty),
			Password = (configuration["Smtp:Password"] ?? string.Empty),
			FromAddress = (configuration["Smtp:FromAddress"] ?? string.Empty),
			FromName = (configuration["Smtp:FromName"] ?? "مدرسين بورسعيد")
		}));
		services.AddSingleton<IEmailSender, SmtpEmailSender>();
		services.AddSingleton<IEmailVerificationTokens, HmacEmailVerificationTokens>();
		services.AddSingleton<IDocumentStorage, Storage.DiskDocumentStorage>();
		services.AddScoped<IAdminQueries, AdminQueries>();
		services.AddScoped<ITeacherQueries, TeacherQueries>();
		services.AddScoped<IFeaturedQueries, FeaturedQueries>();
		services.AddSingleton<IFeatureFlags, FeatureFlags>();
		if ((configuration["Cache:Provider"]?.Trim().ToLowerInvariant() ?? "memory") == "redis")
		{
			services.AddSingleton<ICacheService, RedisCacheService>();
		}
		else
		{
			services.AddMemoryCache();
			services.AddSingleton<ICacheService, MemoryCacheService>();
		}
		return services;
	}
}
