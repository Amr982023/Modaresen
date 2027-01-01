namespace Modaresen.Domain.Common;

/// <summary>Raised when a domain invariant is violated. Mapped to 400 by the API.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
