using System;
using System.Text;
using System.Threading.RateLimiting;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Modaresen.API.Middleware;
using Modaresen.Application;
using Modaresen.Application.Abstractions;
using Modaresen.Infrastructure;
using Modaresen.Infrastructure.Persistence;
using Modaresen.Infrastructure.Persistence.Seed;

public class Program
{
	public static async Task Main(string[] args)
	{
		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
		builder.Services.AddControllers();
		builder.Services.AddApplication();
		builder.Services.AddInfrastructure(builder.Configuration);
		builder.Services.AddRateLimiter(delegate(RateLimiterOptions options)
		{
			options.RejectionStatusCode = 429;
			options.AddPolicy("login", (HttpContext context) => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", (string _) => new FixedWindowRateLimiterOptions
			{
				PermitLimit = 10,
				Window = TimeSpan.FromMinutes(5.0),
				QueueLimit = 0
			}));
			options.AddPolicy("public-write", (HttpContext context) => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", (string _) => new FixedWindowRateLimiterOptions
			{
				PermitLimit = 20,
				Window = TimeSpan.FromMinutes(1.0),
				QueueLimit = 0
			}));
		});
		string jwtKey = builder.Configuration["Auth:JwtKey"];
		if (string.IsNullOrWhiteSpace(jwtKey))
		{
			if (!builder.Environment.IsDevelopment())
			{
				throw new InvalidOperationException("Auth:JwtKey is required outside development.");
			}
			jwtKey = "dev-only-signing-key-modaresen-32chars";
		}
		JwtBearerExtensions.AddJwtBearer(builder.Services.AddAuthentication("Bearer"), (Action<JwtBearerOptions>)delegate(JwtBearerOptions options)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected O, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected O, but got Unknown
			options.TokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidIssuer = (builder.Configuration["Auth:Issuer"] ?? "modaresen"),
				ValidateAudience = true,
				ValidAudience = (builder.Configuration["Auth:Audience"] ?? "modaresen-admin"),
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = (SecurityKey)new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
				ValidateLifetime = true,
				ClockSkew = TimeSpan.FromMinutes(2.0)
			};
		});
		builder.Services.AddAuthorization();
		builder.Services.Configure(delegate(ForwardedHeadersOptions options)
		{
			options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
			options.KnownNetworks.Clear();
			options.KnownProxies.Clear();
		});
		string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
		builder.Services.AddCors(delegate(CorsOptions options)
		{
			options.AddPolicy("Frontend", delegate(CorsPolicyBuilder policy)
			{
				policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
			});
		});
		WebApplication app = builder.Build();
		app.UseForwardedHeaders();
		if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
		{
			using IServiceScope scope = app.Services.CreateScope();
			ModaresenDbContext db = scope.ServiceProvider.GetRequiredService<ModaresenDbContext>();
			IPasswordHasher hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
			RelationalDatabaseFacadeExtensions.Migrate(((DbContext)db).Database);
			await DatabaseSeeder.SeedAsync(db);
			await DatabaseSeeder.BackfillMediaAsync(db);
			await AdminSeeder.SeedAsync(db, app.Configuration, hasher);
		}
		if (!app.Environment.IsDevelopment())
		{
			app.UseHsts();
		}
		app.UseMiddleware<SecurityHeadersMiddleware>(Array.Empty<object>());
		app.UseMiddleware<ExceptionHandlingMiddleware>(Array.Empty<object>());
		app.UseMiddleware<BlockedIpMiddleware>(Array.Empty<object>());
		app.UseMiddleware<IdempotencyMiddleware>(Array.Empty<object>());
		app.UseCors("Frontend");
		app.UseRateLimiter();
		app.UseAuthentication();
		app.UseAuthorization();
		app.MapControllers();
		app.MapGet("/health", (Func<IResult>)(() => Results.Ok(new
		{
			status = "ok"
		})));
		app.Run();
	}
}
