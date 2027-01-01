using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IBlockedIpRepository
{
	Task<BlockedIp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<BlockedIp?> GetByAddressAsync(string ipAddress, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<BlockedIp>> ListAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(BlockedIp entry, CancellationToken cancellationToken = default(CancellationToken));

	void Remove(BlockedIp entry);
}
