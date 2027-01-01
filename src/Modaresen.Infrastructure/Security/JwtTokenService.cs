using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Security;

/// <summary>
/// Issues the dashboard's bearer token. The signing key lives in configuration only
/// (appsettings.Production.json on the server, environment variables in CI), never in the repo.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly string _key;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expiryMinutes;

    public JwtTokenService(IConfiguration configuration)
    {
        _key = configuration["Auth:JwtKey"]
            ?? throw new InvalidOperationException("Auth:JwtKey is missing");
        _issuer = configuration["Auth:Issuer"] ?? "modaresen";
        _audience = configuration["Auth:Audience"] ?? "modaresen-admin";
        _expiryMinutes = int.TryParse(configuration["Auth:ExpiryMinutes"], out var minutes) ? minutes : 720;

        if (_key.Length < 32)
            throw new InvalidOperationException("Auth:JwtKey must be at least 32 characters");
    }

    public JwtToken CreateAccessToken(Guid userId, string displayName, IEnumerable<string> permissions)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(_expiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, displayName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        claims.AddRange(permissions.Select(p => new Claim(ClaimTypes.Role, p)));

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new JwtToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
