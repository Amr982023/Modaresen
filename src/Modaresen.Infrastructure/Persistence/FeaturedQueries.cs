using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence;

public class FeaturedQueries : IFeaturedQueries
{
	private readonly ModaresenDbContext _db;

	public FeaturedQueries(ModaresenDbContext db)
	{
		_db = db;
	}

	public async Task<IReadOnlyList<AdminSubscriptionRowDto>> GetAdminSubscriptionsAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		var rows = await (
			from s in _db.TeacherSubscriptions.AsNoTracking()
			join t in _db.Teachers.AsNoTracking() on s.TeacherId equals t.Id
			orderby s.CreatedAt descending
			select new { s, t.Name, t.Slug }).ToListAsync(cancellationToken);

		return rows.Select(r => new AdminSubscriptionRowDto(
			r.s.Id,
			r.s.TeacherId,
			r.Name,
			r.Slug,
			r.s.PlanName,
			r.s.PricePaid,
			r.s.Status.ToString(),
			r.s.PaymentReference,
			r.s.Note,
			r.s.CreatedAt,
			r.s.ActivatedAt,
			r.s.ExpiresAt)).ToList();
	}
}
