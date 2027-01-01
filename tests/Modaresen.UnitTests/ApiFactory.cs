using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Modaresen.Infrastructure.Persistence;
using Modaresen.Infrastructure.Persistence.Seed;

namespace Modaresen.UnitTests;

/// <summary>
/// Boots the real API against a real (SQLite) database so the endpoints are exercised over HTTP.
/// The schema comes from the EF model, and the same seeder that production uses fills it.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public const string AdminEmail = "admin@modaresen.test";
    public const string AdminPassword = "Admin-For-Tests-123!";

    /// <summary>
    /// Environment variables rather than an added configuration source: the API reads its signing
    /// key before the host is built, so the values have to be visible when the builder is created.
    /// </summary>
    private static void UseTestConfiguration()
    {
        Environment.SetEnvironmentVariable("Auth__JwtKey", "test-only-signing-key-modaresen-32chars");
        Environment.SetEnvironmentVariable("Auth__Issuer", "modaresen");
        Environment.SetEnvironmentVariable("Auth__Audience", "modaresen-admin");
        Environment.SetEnvironmentVariable("Admin__Email", AdminEmail);
        Environment.SetEnvironmentVariable("Admin__Password", AdminPassword);
        Environment.SetEnvironmentVariable("Admin__DisplayName", "مدير الاختبار");
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _connection.Open();
        UseTestConfiguration();

        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ModaresenDbContext>));
            if (descriptor is not null) services.Remove(descriptor);

            services.AddDbContext<ModaresenDbContext>(options => options.UseSqlite(_connection));
        });

        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ModaresenDbContext>();
        context.Database.EnsureCreated();
        DatabaseSeeder.SeedAsync(context).GetAwaiter().GetResult();
        var hasher = scope.ServiceProvider.GetRequiredService<Modaresen.Application.Abstractions.IPasswordHasher>();
        AdminSeeder.SeedAsync(context, host.Services.GetRequiredService<IConfiguration>(), hasher).GetAwaiter().GetResult();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
