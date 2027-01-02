using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Email;

public class HmacEmailVerificationTokens : IEmailVerificationTokens
{
	private readonly byte[] _key;

	public HmacEmailVerificationTokens(IConfiguration configuration)
	{
		string s = configuration["Auth:JwtKey"] ?? throw new InvalidOperationException("Auth:JwtKey is missing");
		_key = Encoding.UTF8.GetBytes(s);
	}

	public string Create(Guid accountId, string email, TimeSpan lifetime, string purpose = "verify")
	{
		long value = DateTimeOffset.UtcNow.Add(lifetime).ToUnixTimeSeconds();
		string text = $"{accountId:N}|{value}|{purpose}|{email.Trim().ToLowerInvariant()}";
		return Base64Url(Encoding.UTF8.GetBytes(text)) + "." + Base64Url(Sign(text));
	}

	public Guid? Validate(string token, out string email, string purpose = "verify")
	{
		email = string.Empty;
		if (string.IsNullOrWhiteSpace(token))
		{
			return null;
		}
		string[] array = token.Split('.');
		if (array.Length != 2)
		{
			return null;
		}
		string @string;
		try
		{
			@string = Encoding.UTF8.GetString(FromBase64Url(array[0]));
		}
		catch
		{
			return null;
		}
		string s = Base64Url(Sign(@string));
		if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(s), Encoding.UTF8.GetBytes(array[1])))
		{
			return null;
		}
		string[] array2 = @string.Split('|');
		// Tokens minted before the purpose was added carry three parts and only ever meant verification.
		if (array2.Length == 3)
		{
			array2 = new string[4] { array2[0], array2[1], "verify", array2[2] };
		}
		if (array2.Length != 4)
		{
			return null;
		}
		if (!string.Equals(array2[2], purpose, StringComparison.Ordinal))
		{
			return null;
		}
		if (!Guid.TryParseExact(array2[0], "N", out var result))
		{
			return null;
		}
		if (!long.TryParse(array2[1], out var result2))
		{
			return null;
		}
		if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > result2)
		{
			return null;
		}
		email = array2[3];
		return result;
	}

	private byte[] Sign(string payload)
	{
		return HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(payload));
	}

	private static string Base64Url(byte[] bytes)
	{
		return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-')
			.Replace('/', '_');
	}

	private static byte[] FromBase64Url(string value)
	{
		string text = value.Replace('-', '+').Replace('_', '/');
		text += new string('=', (4 - text.Length % 4) % 4);
		return Convert.FromBase64String(text);
	}
}
