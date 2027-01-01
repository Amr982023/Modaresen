using System;

namespace Modaresen.Application.Common.Exceptions;

public class ForbiddenException : Exception
{
	public ForbiddenException(string message = "forbidden")
		: base(message)
	{
	}
}
