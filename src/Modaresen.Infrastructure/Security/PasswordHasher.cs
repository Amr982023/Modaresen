using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Security;

/// <summary>Implementation lives in Infrastructure; only the abstraction is in Application.</summary>
public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
