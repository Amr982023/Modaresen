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

public class ContactRequestRepository : GenericRepository<ContactRequest>, IContactRequestRepository, IRepository<ContactRequest>
{
	public ContactRequestRepository(ModaresenDbContext context)
		: base(context)
	{
	}

	public async Task<ContactRequestStatusRow?> GetStatusAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		var anon = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(from r in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)Context.ContactRequests)
			join t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)Context.Teachers) on r.TeacherId equals t.Id
			where r.Id == id
			select new { r, t }, cancellationToken);
		if (anon == null)
		{
			return null;
		}
		bool flag = anon.r.TeacherPhoneIsVisible && !string.IsNullOrWhiteSpace(anon.t.PhoneNumber);
		return new ContactRequestStatusRow(anon.r.Id, anon.r.Status.ToString(), anon.t.Name, anon.t.Slug, flag ? anon.t.PhoneNumber : null, flag, anon.r.CreatedAt, anon.r.AcceptedAt);
	}

	public Task<ContactRequest?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (NpgsqlDatabaseFacadeExtensions.IsNpgsql(((DbContext)Context).Database))
		{
			return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<ContactRequest>(RelationalQueryableExtensions.FromSqlInterpolated<ContactRequest>(Context.ContactRequests, (FormattableString)$"SELECT * FROM \"ContactRequests\" WHERE \"Id\" = {id} FOR UPDATE"), cancellationToken);
		}
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<ContactRequest>((IQueryable<ContactRequest>)Context.ContactRequests, (Expression<Func<ContactRequest, bool>>)((ContactRequest r) => r.Id == id), cancellationToken);
	}

	public Task<ContactRequest?> GetOpenForStudentAsync(Guid teacherId, Guid studentUserId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<ContactRequest>((IQueryable<ContactRequest>)Set, (Expression<Func<ContactRequest, bool>>)((ContactRequest r) => r.TeacherId == teacherId && r.StudentUserId == studentUserId && ((int)r.Status == 1 || (int)r.Status == 2)), cancellationToken);
	}

	public async Task<IReadOnlyList<ContactRequest>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync<ContactRequest>((IQueryable<ContactRequest>)(from r in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)Set)
			where r.TeacherId == teacherId
			orderby r.CreatedAt descending
			select r), cancellationToken);
	}
}
