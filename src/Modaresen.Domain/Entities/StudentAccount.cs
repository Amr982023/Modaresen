using System;
using Modaresen.Domain.Common;

namespace Modaresen.Domain.Entities;

public class StudentAccount
{
	public Guid Id { get; private set; }

	public string Email { get; private set; } = string.Empty;


	public string DisplayName { get; private set; } = string.Empty;


	public string PasswordHash { get; private set; } = string.Empty;


	public bool IsActive { get; private set; } = true;


	public bool EmailVerified { get; private set; }

	public DateTimeOffset CreatedAt { get; private set; }

	public DateTimeOffset? LastLoginAt { get; private set; }

	private StudentAccount()
	{
	}

	public static StudentAccount Create(string email, string displayName, string passwordHash)
	{
		if (string.IsNullOrWhiteSpace(email))
		{
			throw new DomainException("email is required");
		}
		if (string.IsNullOrWhiteSpace(displayName))
		{
			throw new DomainException("name is required");
		}
		if (string.IsNullOrWhiteSpace(passwordHash))
		{
			throw new DomainException("password is required");
		}
		return new StudentAccount
		{
			Id = Guid.NewGuid(),
			Email = NormalizeEmail(email),
			DisplayName = displayName.Trim(),
			PasswordHash = passwordHash,
			CreatedAt = DateTimeOffset.UtcNow
		};
	}

	public static string NormalizeEmail(string email)
	{
		return (email ?? string.Empty).Trim().ToLowerInvariant();
	}

	public void RecordLogin()
	{
		LastLoginAt = DateTimeOffset.UtcNow;
	}

	public void MarkEmailVerified()
	{
		EmailVerified = true;
	}

	public void Rename(string displayName)
	{
		if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length < 3)
		{
			throw new DomainException("الاسم لازم يكون 3 حروف على الأقل");
		}
		DisplayName = displayName.Trim();
	}

	public void ChangePassword(string passwordHash)
	{
		if (string.IsNullOrWhiteSpace(passwordHash))
		{
			throw new DomainException("password is required");
		}
		PasswordHash = passwordHash;
	}
}
