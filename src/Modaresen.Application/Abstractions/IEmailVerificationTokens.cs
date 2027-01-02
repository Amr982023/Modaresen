using System;

namespace Modaresen.Application.Abstractions;

public interface IEmailVerificationTokens
{
	/// <summary>purpose keeps a verification link from being usable as a password reset link.</summary>
	string Create(Guid accountId, string email, TimeSpan lifetime, string purpose = "verify");

	Guid? Validate(string token, out string email, string purpose = "verify");
}
