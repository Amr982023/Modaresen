using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class FeaturedRepository : IFeaturedRepository
{
	private readonly ModaresenDbContext _db;

	public FeaturedRepository(ModaresenDbContext db)
	{
		_db = db;
	}

	public async Task<IReadOnlyList<FeaturedPlan>> GetPlansAsync(bool activeOnly, CancellationToken cancellationToken = default(CancellationToken))
	{
		IQueryable<FeaturedPlan> query = _db.FeaturedPlans.AsNoTracking();
		if (activeOnly)
		{
			query = query.Where(p => p.IsActive);
		}
		return await query.OrderBy(p => p.SortOrder).ThenBy(p => p.Name).ToListAsync(cancellationToken);
	}

	public Task<FeaturedPlan?> GetPlanAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _db.FeaturedPlans.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
	}

	public async Task AddPlanAsync(FeaturedPlan plan, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _db.FeaturedPlans.AddAsync(plan, cancellationToken);
	}

	public Task<TeacherSubscription?> GetLatestForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _db.TeacherSubscriptions
			.AsNoTracking()
			.Where(s => s.TeacherId == teacherId)
			.OrderByDescending(s => s.CreatedAt)
			.FirstOrDefaultAsync(cancellationToken);
	}

	public Task<TeacherSubscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _db.TeacherSubscriptions.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
	}

	public async Task<IReadOnlyList<TeacherSubscription>> GetSubscriptionsAsync(Guid? teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		IQueryable<TeacherSubscription> query = _db.TeacherSubscriptions.AsNoTracking();
		if (teacherId.HasValue)
		{
			query = query.Where(s => s.TeacherId == teacherId.Value);
		}
		return await query.OrderByDescending(s => s.CreatedAt).ToListAsync(cancellationToken);
	}

	public async Task AddSubscriptionAsync(TeacherSubscription subscription, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _db.TeacherSubscriptions.AddAsync(subscription, cancellationToken);
	}

	public async Task<IReadOnlyList<Guid>> ActiveTeacherIdsAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		DateTimeOffset now = DateTimeOffset.UtcNow;
		return await _db.TeacherSubscriptions
			.AsNoTracking()
			.Where(s => s.Status == SubscriptionStatus.Active && s.ExpiresAt != null && s.ExpiresAt > now)
			.Select(s => s.TeacherId)
			.Distinct()
			.ToListAsync(cancellationToken);
	}

	public Task<bool> IsActiveAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		DateTimeOffset now = DateTimeOffset.UtcNow;
		return _db.TeacherSubscriptions
			.AsNoTracking()
			.AnyAsync(s => s.TeacherId == teacherId && s.Status == SubscriptionStatus.Active && s.ExpiresAt != null && s.ExpiresAt > now, cancellationToken);
	}
}
