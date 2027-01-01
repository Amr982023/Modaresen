using BCrypt.Net;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
	public string Hash(string password)
	{
		return global::BCrypt.Net.BCrypt.HashPassword(password);
	}

	public bool Verify(string password, string hash)
	{
		return global::BCrypt.Net.BCrypt.Verify(password, hash, false, (HashType)1);
	}
}
