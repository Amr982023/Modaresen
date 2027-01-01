using Modaresen.Domain.Common;

namespace Modaresen.Domain.Entities;

/// <summary>A dashboard operator. Only these accounts can reach /api/admin.</summary>
public class AdminUser
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    private AdminUser() { }

    public static AdminUser Create(string email, string passwordHash, string displayName)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new DomainException("email is required");
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new DomainException("password is required");

        return new AdminUser
        {
            Id = Guid.NewGuid(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? email.Trim() : displayName.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void RecordLogin() => LastLoginAt = DateTimeOffset.UtcNow;

    public void ChangePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new DomainException("password is required");
        PasswordHash = passwordHash;
    }

    public void Disable() => IsActive = false;
}
