namespace Modaresen.Application.Abstractions;

public record JwtToken(string Value, DateTimeOffset ExpiresAt);

/// <summary>Declared in Application, implemented in Infrastructure.</summary>
public interface IJwtTokenService
{
    JwtToken CreateAccessToken(Guid userId, string displayName, IEnumerable<string> permissions);
}
