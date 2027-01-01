namespace Modaresen.Application.Common.Exceptions;

/// <summary>Wrong credentials, or an account that may not sign in. Mapped to 401 by the API.</summary>
public class AuthenticationFailedException : Exception
{
    public AuthenticationFailedException(string message = "invalid credentials") : base(message) { }
}
