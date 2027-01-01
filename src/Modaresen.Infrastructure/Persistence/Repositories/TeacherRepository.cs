using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository, IRepository<Teacher>
{
	public TeacherRepository(ModaresenDbContext context)
		: base(context)
	{
	}

	public Task<Teacher?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default(CancellationToken))
	{
		string slug2 = slug;
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Teacher>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherArea, Area>((IIncludableQueryable<Teacher, IEnumerable<TeacherArea>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherArea>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherVideo>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<VerificationRecord>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Area>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Grade>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Subject>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, Area>(EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)Set), (Expression<Func<Teacher, Area>>)((Teacher t) => t.HomeArea)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Subject>>)((TeacherPrice p) => p.Subject)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Grade>>)((TeacherPrice p) => p.Grade)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Area>>)((TeacherPrice p) => p.Area)), (Expression<Func<Teacher, IReadOnlyCollection<VerificationRecord>>>)((Teacher t) => t.Verifications)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherVideo>>>)((Teacher t) => t.Videos)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherArea>>>)((Teacher t) => t.Areas)), (Expression<Func<TeacherArea, Area>>)((TeacherArea a) => a.Area)), (Expression<Func<Teacher, bool>>)((Teacher t) => t.Slug == slug2 && t.IsActive && (int)t.PublicationStatus == 1), cancellationToken);
	}

	public Task<Teacher?> GetWithVerificationsAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Teacher>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<VerificationRecord>>((IQueryable<Teacher>)Set, (Expression<Func<Teacher, IReadOnlyCollection<VerificationRecord>>>)((Teacher t) => t.Verifications)), (Expression<Func<Teacher, bool>>)((Teacher t) => t.Id == id), cancellationToken);
	}

	public Task<Teacher?> GetWithVideosAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Teacher>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherVideo>>((IQueryable<Teacher>)Set, (Expression<Func<Teacher, IReadOnlyCollection<TeacherVideo>>>)((Teacher t) => t.Videos)), (Expression<Func<Teacher, bool>>)((Teacher t) => t.Id == id), cancellationToken);
	}

	/// <summary>
	/// The teacher as its owner sees it: everything the teacher area edits, tracked so a price can be
	/// added or removed in the same request.
	/// </summary>
	public Task<Teacher?> GetForOwnerAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Set
			.Include((Teacher t) => t.HomeArea)
			.Include((Teacher t) => t.Prices).ThenInclude((TeacherPrice p) => p.Subject)
			.Include((Teacher t) => t.Prices).ThenInclude((TeacherPrice p) => p.Grade)
			.Include((Teacher t) => t.Prices).ThenInclude((TeacherPrice p) => p.Area)
			.Include((Teacher t) => t.Verifications)
			.Include((Teacher t) => t.Videos)
			.Include((Teacher t) => t.Areas).ThenInclude((TeacherArea a) => a.Area)
			.FirstOrDefaultAsync((Teacher t) => t.Id == id, cancellationToken);
	}

	public async Task<(IReadOnlyList<Teacher> Items, int Total)> SearchAsync(TeacherSearchCriteria criteria, CancellationToken cancellationToken = default(CancellationToken))
	{
		TeacherSearchCriteria criteria2 = criteria;
		// A teacher with no price point cannot be shown as a result: the card needs a price,
		// and a profile with no price is not a listing. Keeping them out of search also keeps
		// the card projection safe, since it reads the first matching price.
		IQueryable<Teacher> query = from t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)Set)
			where t.IsActive && (int)t.PublicationStatus == 1 && t.Prices.Any()
			select t;
		if (criteria2.SubjectId.HasValue || criteria2.GradeId.HasValue || criteria2.AreaId.HasValue || criteria2.Mode.HasValue || criteria2.MaxPrice.HasValue)
		{
			query = query.Where((Teacher t) => t.Prices.Any((TeacherPrice p) => (criteria2.SubjectId == null || (int?)p.SubjectId == criteria2.SubjectId) && (criteria2.GradeId == null || (int?)p.GradeId == criteria2.GradeId) && (criteria2.AreaId == null || (int?)p.AreaId == criteria2.AreaId) && (criteria2.Mode == null || (int?)(int)p.Mode == criteria2.Mode) && (criteria2.MaxPrice == null || (decimal?)p.PricePerHour <= criteria2.MaxPrice)));
		}
		if (!string.IsNullOrWhiteSpace(criteria2.Query))
		{
			string term = criteria2.Query.Trim();
			query = query.Where((Teacher t) => t.Name.Contains(term) || t.Headline.Contains(term));
		}
		int total = await EntityFrameworkQueryableExtensions.CountAsync<Teacher>(query, cancellationToken);
		string sort = criteria2.Sort;
		IOrderedQueryable<Teacher> orderedQueryable;
		if (criteria2.FeaturedFirst)
		{
			// Paid listings come first, then the sort the visitor asked for.
			DateTimeOffset now = DateTimeOffset.UtcNow;
			Expression<Func<Teacher, bool>> featured = (Teacher t) => Context.Set<TeacherSubscription>().Any((TeacherSubscription s) => s.TeacherId == t.Id && s.Status == SubscriptionStatus.Active && s.ExpiresAt != null && s.ExpiresAt > now);
			orderedQueryable = sort switch
			{
				"price_asc" => query.OrderByDescending(featured).ThenBy((Teacher t) => t.Prices.Min((TeacherPrice p) => p.PricePerHour)),
				"price_desc" => query.OrderByDescending(featured).ThenByDescending((Teacher t) => t.Prices.Min((TeacherPrice p) => p.PricePerHour)),
				_ => query.OrderByDescending(featured).ThenByDescending((Teacher t) => t.RatingAverage).ThenByDescending((Teacher t) => t.ReviewCount)
			};
		}
		else
		{
			orderedQueryable = sort == "price_asc"
				? query.OrderBy((Teacher t) => t.Prices.Min((TeacherPrice p) => p.PricePerHour))
				: sort == "price_desc"
					? query.OrderByDescending((Teacher t) => t.Prices.Min((TeacherPrice p) => p.PricePerHour))
					: query.OrderByDescending((Teacher t) => t.RatingAverage).ThenByDescending((Teacher t) => t.ReviewCount);
		}
		query = orderedQueryable;
		return (Items: await EntityFrameworkQueryableExtensions.ToListAsync<Teacher>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<VerificationRecord>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Area>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Grade>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Subject>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>(query.Skip((criteria2.Page - 1) * criteria2.PageSize).Take(criteria2.PageSize), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Subject>>)((TeacherPrice p) => p.Subject)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Grade>>)((TeacherPrice p) => p.Grade)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Area>>)((TeacherPrice p) => p.Area)), (Expression<Func<Teacher, IReadOnlyCollection<VerificationRecord>>>)((Teacher t) => t.Verifications)), cancellationToken), Total: total);
	}

	public async Task<IReadOnlyList<Teacher>> GetFeaturedAsync(int take, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<Teacher>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<VerificationRecord>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Area>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Grade>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((IQueryable<Teacher>)EntityFrameworkQueryableExtensions.ThenInclude<Teacher, TeacherPrice, Subject>((IIncludableQueryable<Teacher, IEnumerable<TeacherPrice>>)(object)EntityFrameworkQueryableExtensions.Include<Teacher, IReadOnlyCollection<TeacherPrice>>((from t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)Set)
			where t.IsActive
			orderby t.RatingAverage descending, t.ReviewCount descending
			select t).Take(take), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Subject>>)((TeacherPrice p) => p.Subject)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Grade>>)((TeacherPrice p) => p.Grade)), (Expression<Func<Teacher, IReadOnlyCollection<TeacherPrice>>>)((Teacher t) => t.Prices)), (Expression<Func<TeacherPrice, Area>>)((TeacherPrice p) => p.Area)), (Expression<Func<Teacher, IReadOnlyCollection<VerificationRecord>>>)((Teacher t) => t.Verifications)), cancellationToken);
	}

	public Task<int> CountAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.CountAsync<Teacher>((IQueryable<Teacher>)Set, (Expression<Func<Teacher, bool>>)((Teacher t) => t.IsActive), cancellationToken);
	}

	public async Task<IReadOnlyList<Teacher>> GetBillableAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<Teacher>(from t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)Set)
			where !t.IsDeleted
			select t, cancellationToken);
	}
}
