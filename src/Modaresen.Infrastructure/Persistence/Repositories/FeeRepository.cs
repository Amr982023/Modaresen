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

public class FeeRepository : IFeeRepository
{
	private readonly ModaresenDbContext _context;

	public FeeRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public Task<FeeCharge?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<FeeCharge>((IQueryable<FeeCharge>)_context.FeeCharges, (Expression<Func<FeeCharge, bool>>)((FeeCharge f) => f.Id == id), cancellationToken);
	}

	public Task<FeeCharge?> GetForTeacherAsync(Guid teacherId, string periodLabel, CancellationToken cancellationToken = default(CancellationToken))
	{
		string periodLabel2 = periodLabel;
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<FeeCharge>((IQueryable<FeeCharge>)_context.FeeCharges, (Expression<Func<FeeCharge, bool>>)((FeeCharge f) => f.TeacherId == teacherId && f.PeriodLabel == periodLabel2), cancellationToken);
	}

	public Task<bool> AnyForPeriodAsync(string periodLabel, CancellationToken cancellationToken = default(CancellationToken))
	{
		string periodLabel2 = periodLabel;
		return EntityFrameworkQueryableExtensions.AnyAsync<FeeCharge>((IQueryable<FeeCharge>)_context.FeeCharges, (Expression<Func<FeeCharge, bool>>)((FeeCharge f) => f.PeriodLabel == periodLabel2), cancellationToken);
	}

	public async Task<IReadOnlyList<FeeCharge>> GetByTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<FeeCharge>((IQueryable<FeeCharge>)(from f in EntityFrameworkQueryableExtensions.AsNoTracking<FeeCharge>((IQueryable<FeeCharge>)_context.FeeCharges)
			where f.TeacherId == teacherId
			orderby f.PeriodLabel descending
			select f), cancellationToken);
	}

	public async Task AddAsync(FeeCharge charge, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.FeeCharges.AddAsync(charge, cancellationToken);
	}

	public async Task AddRangeAsync(IEnumerable<FeeCharge> charges, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.FeeCharges.AddRangeAsync(charges, cancellationToken);
	}
}
