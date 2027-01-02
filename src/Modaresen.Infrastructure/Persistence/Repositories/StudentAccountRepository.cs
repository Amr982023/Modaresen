using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class StudentAccountRepository : IStudentAccountRepository
{
	private readonly ModaresenDbContext _context;

	public StudentAccountRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public Task<StudentAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<StudentAccount>((IQueryable<StudentAccount>)_context.StudentAccounts, (Expression<Func<StudentAccount, bool>>)((StudentAccount a) => a.Id == id), cancellationToken);
	}

	public Task<StudentAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken))
	{
		string normalized = StudentAccount.NormalizeEmail(email);
		return EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<StudentAccount>((IQueryable<StudentAccount>)_context.StudentAccounts, (Expression<Func<StudentAccount, bool>>)((StudentAccount a) => a.Email == normalized), cancellationToken);
	}

	public async Task AddAsync(StudentAccount account, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _context.StudentAccounts.AddAsync(account, cancellationToken);
	}

	public async Task<StudentRequestDetailRow?> GetRequestDetailAsync(Guid accountId, Guid requestId, CancellationToken cancellationToken = default(CancellationToken))
	{
		var row = await (
			from r in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)_context.ContactRequests)
			join t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_context.Teachers) on r.TeacherId equals t.Id
			join s in EntityFrameworkQueryableExtensions.AsNoTracking<Subject>((IQueryable<Subject>)_context.Subjects) on r.SubjectId equals s.Id
			join g in EntityFrameworkQueryableExtensions.AsNoTracking<Grade>((IQueryable<Grade>)_context.Grades) on r.GradeId equals g.Id
			join a in EntityFrameworkQueryableExtensions.AsNoTracking<Area>((IQueryable<Area>)_context.Areas) on r.AreaId equals a.Id
			where r.Id == requestId && r.StudentUserId == accountId
			select new { r, t, s, g, a }).FirstOrDefaultAsync(cancellationToken);
		if (row == null)
		{
			return null;
		}
		Review? review = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Review>(
			EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)_context.Reviews),
			(Expression<Func<Review, bool>>)((Review v) => v.ContactRequestId == requestId),
			cancellationToken);
		string? phone = row.r.TeacherPhoneIsVisible ? row.t.PhoneNumber : null;
		return new StudentRequestDetailRow(
			row.r.Id,
			row.t.Name,
			row.t.Slug,
			row.t.Headline,
			row.s.Name,
			row.g.Name,
			row.a.Name,
			row.r.Mode == SessionMode.Online ? "أونلاين" : "حضوري",
			row.r.Status.ToString(),
			row.r.CreatedAt,
			row.r.AcceptedAt,
			row.r.ConfirmedAt,
			row.r.StudentConfirmedAt != null,
			row.r.TeacherConfirmedAt != null,
			row.r.Status == ContactRequestStatus.Confirmed && review == null,
			review != null,
			phone,
			review?.Score,
			review?.Text,
			review?.CreatedAt);
	}

	public async Task<StudentHistoryRow?> GetHistoryAsync(Guid accountId, CancellationToken cancellationToken = default(CancellationToken))
	{
		StudentAccount account = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<StudentAccount>(EntityFrameworkQueryableExtensions.AsNoTracking<StudentAccount>((IQueryable<StudentAccount>)_context.StudentAccounts), (Expression<Func<StudentAccount, bool>>)((StudentAccount a) => a.Id == accountId), cancellationToken);
		if (account == null)
		{
			return null;
		}
		var requests = await EntityFrameworkQueryableExtensions.ToListAsync(from r in EntityFrameworkQueryableExtensions.AsNoTracking<ContactRequest>((IQueryable<ContactRequest>)_context.ContactRequests)
			join t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_context.Teachers) on r.TeacherId equals t.Id
			where r.StudentUserId == accountId
			orderby r.CreatedAt descending
			select new { r, t }, cancellationToken);
		var source = await EntityFrameworkQueryableExtensions.ToListAsync(from rv in EntityFrameworkQueryableExtensions.AsNoTracking<Review>((IQueryable<Review>)_context.Reviews)
			join t in EntityFrameworkQueryableExtensions.AsNoTracking<Teacher>((IQueryable<Teacher>)_context.Teachers) on rv.TeacherId equals t.Id
			where rv.StudentUserId == accountId
			orderby rv.CreatedAt descending
			select new { rv, t }, cancellationToken);
		HashSet<Guid> reviewedRequestIds = source.Select(x => x.rv.ContactRequestId).ToHashSet();
		List<StudentRequestRow> requests2 = requests.Select(x => new StudentRequestRow(x.r.Id, x.t.Name, x.t.Slug, x.r.Status.ToString(), x.r.CreatedAt, x.r.AcceptedAt, x.r.Status == ContactRequestStatus.Confirmed && !reviewedRequestIds.Contains(x.r.Id), reviewedRequestIds.Contains(x.r.Id), x.r.StudentConfirmedAt != null, x.r.TeacherConfirmedAt != null)).ToList();
		List<StudentReviewRow> reviews = source.Select(x => new StudentReviewRow(x.rv.Id, x.t.Name, x.t.Slug, x.rv.Score, x.rv.Text, x.rv.CreatedAt)).ToList();
		return new StudentHistoryRow(account.Id, account.DisplayName, account.Email, requests2, reviews);
	}
}
