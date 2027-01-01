using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _connection.Open();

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

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
