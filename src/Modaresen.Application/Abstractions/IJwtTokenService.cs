namespace Modaresen.Application.Abstractions;

/// <summary>Declared in Application, implemented in Infrastructure.</summary>
public interface IJwtTokenService
{
    string CreateAccessToken(Guid userId, string displayName, IEnumerable<string> permissions);
}
