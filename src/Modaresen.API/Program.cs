using Modaresen.API.Middleware;
using Microsoft.EntityFrameworkCore;
using Modaresen.Application;
using Modaresen.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// CORS for the deployed frontend. The origin comes from configuration, never hardcoded.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Shared hosting cannot run `dotnet ef` against the database, so the app migrates and seeds itself
// on first start when the host configuration asks for it. Off by default.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<Modaresen.Infrastructure.Persistence.ModaresenDbContext>();
    db.Database.Migrate();
    await Modaresen.Infrastructure.Persistence.Seed.DatabaseSeeder.SeedAsync(db);
    await Modaresen.Infrastructure.Persistence.Seed.DatabaseSeeder.BackfillMediaAsync(db);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors("Frontend");
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

/// <summary>Exposed so integration tests can boot the real host.</summary>
public partial class Program { }
