using System;

namespace Modaresen.Application.Common.Exceptions;

public class AuthenticationFailedException : Exception
{
	public AuthenticationFailedException(string message = "invalid credentials")
		: base(message)
	{
	}
}
