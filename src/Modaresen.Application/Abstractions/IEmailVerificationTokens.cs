using System;

namespace Modaresen.Application.Abstractions;

public interface IEmailVerificationTokens
{
	string Create(Guid accountId, string email, TimeSpan lifetime);

	Guid? Validate(string token, out string email);
}
