using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Security;

public class JwtTokenService : IJwtTokenService
{
	private readonly string _key;

	private readonly string _issuer;

	private readonly string _audience;

	private readonly int _expiryMinutes;

	public JwtTokenService(IConfiguration configuration)
	{
		_key = configuration["Auth:JwtKey"] ?? throw new InvalidOperationException("Auth:JwtKey is missing");
		_issuer = configuration["Auth:Issuer"] ?? "modaresen";
		_audience = configuration["Auth:Audience"] ?? "modaresen-admin";
		_expiryMinutes = (int.TryParse(configuration["Auth:ExpiryMinutes"], out var result) ? result : 720);
		if (_key.Length < 32)
		{
			throw new InvalidOperationException("Auth:JwtKey must be at least 32 characters");
		}
	}

	public JwtToken CreateAccessToken(Guid userId, string displayName, IEnumerable<string> permissions)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		DateTimeOffset expiresAt = DateTimeOffset.UtcNow.AddMinutes(_expiryMinutes);
		List<Claim> list = new List<Claim>
		{
			new Claim("sub", userId.ToString()),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", userId.ToString()),
			new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", displayName),
			new Claim("jti", Guid.NewGuid().ToString("N"))
		};
		list.AddRange(permissions.Select((string p) => new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", p)));
		SigningCredentials val = new SigningCredentials((SecurityKey)new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)), "HS256");
		JwtSecurityToken val2 = new JwtSecurityToken(_issuer, _audience, (IEnumerable<Claim>)list, (DateTime?)DateTime.UtcNow, (DateTime?)expiresAt.UtcDateTime, val);
		return new JwtToken(((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)val2), expiresAt);
	}
}
