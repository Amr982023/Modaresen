using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class BlockedIpRepository : IBlockedIpRepository
{
	private readonly ModaresenDbContext _context;

	public BlockedIpRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public Task<BlockedIp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<BlockedIp>((IQueryable<BlockedIp>)_context.BlockedIps, (Expression<Func<BlockedIp, bool>>)((BlockedIp b) => b.Id == id), cancellationToken);
	}

	public Task<BlockedIp?> GetByAddressAsync(string ipAddress, CancellationToken cancellationToken = default(CancellationToken))
	{
		string ipAddress2 = ipAddress;
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<BlockedIp>((IQueryable<BlockedIp>)_context.BlockedIps, (Expression<Func<BlockedIp, bool>>)((BlockedIp b) => b.IpAddress == ipAddress2), cancellationToken);
	}

	public async Task<IReadOnlyList<BlockedIp>> ListAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<BlockedIp>((IQueryable<BlockedIp>)(from b in EntityFrameworkQueryableExtensions.AsNoTracking<BlockedIp>((IQueryable<BlockedIp>)_context.BlockedIps)
			orderby b.CreatedAt descending
			select b), cancellationToken);
	}

	public async Task AddAsync(BlockedIp entry, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.BlockedIps.AddAsync(entry, cancellationToken);
	}

	public void Remove(BlockedIp entry)
	{
		_context.BlockedIps.Remove(entry);
	}
}
