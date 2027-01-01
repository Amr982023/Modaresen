using System;
using Modaresen.Domain.Common;

namespace Modaresen.Domain.Entities;

public class TeacherAccount : IConcurrencyGuarded
{
	public Guid Id { get; private set; }

	public Guid TeacherId { get; private set; }

	public string Email { get; private set; } = string.Empty;


	public string PasswordHash { get; private set; } = string.Empty;


	public bool IsActive { get; private set; } = true;


	public bool EmailVerified { get; private set; }

	public DateTimeOffset CreatedAt { get; private set; }

	public DateTimeOffset? LastLoginAt { get; private set; }

	public Guid RowVersion { get; set; } = Guid.NewGuid();


	private TeacherAccount()
	{
	}

	public static TeacherAccount Create(Guid teacherId, string email, string passwordHash)
	{
		if (teacherId == Guid.Empty)
		{
			throw new DomainException("teacher is required");
		}
		if (string.IsNullOrWhiteSpace(email))
		{
			throw new DomainException("email is required");
		}
		if (string.IsNullOrWhiteSpace(passwordHash))
		{
			throw new DomainException("password is required");
		}
		return new TeacherAccount
		{
			Id = Guid.NewGuid(),
			TeacherId = teacherId,
			Email = email.Trim().ToLowerInvariant(),
			PasswordHash = passwordHash,
			CreatedAt = DateTimeOffset.UtcNow
		};
	}

	public void RecordLogin()
	{
		LastLoginAt = DateTimeOffset.UtcNow;
	}

	public void MarkEmailVerified()
	{
		EmailVerified = true;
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
