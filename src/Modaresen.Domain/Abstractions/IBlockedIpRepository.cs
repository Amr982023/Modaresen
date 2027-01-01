using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IBlockedIpRepository
{
    Task<BlockedIp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BlockedIp?> GetByAddressAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BlockedIp>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(BlockedIp entry, CancellationToken cancellationToken = default);
    void Remove(BlockedIp entry);
}
