using Modaresen.Domain.Common;

namespace Modaresen.Domain.Entities;

/// <summary>An address the API refuses to serve, used for abuse that the request itself proves.</summary>
public class BlockedIp
{
    public Guid Id { get; private set; }
    public string IpAddress { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;
    public string CreatedBy { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private BlockedIp() { }

    public static BlockedIp Create(string ipAddress, string reason, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(ipAddress)) throw new DomainException("ip address is required");

        return new BlockedIp
        {
            Id = Guid.NewGuid(),
            IpAddress = ipAddress.Trim(),
            Reason = reason?.Trim() ?? string.Empty,
            CreatedBy = createdBy?.Trim() ?? string.Empty,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
