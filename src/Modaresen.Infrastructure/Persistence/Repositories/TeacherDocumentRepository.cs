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

public class TeacherDocumentRepository : ITeacherDocumentRepository
{
	private readonly ModaresenDbContext _context;

	public TeacherDocumentRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public Task<TeacherDocument?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _context.TeacherDocuments.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
	}

	public Task AddAsync(TeacherDocument entity, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _context.TeacherDocuments.AddAsync(entity, cancellationToken).AsTask();
	}

	public Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<TeacherDocument, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _context.TeacherDocuments.AnyAsync(predicate, cancellationToken);
	}

	public async Task<IReadOnlyList<TeacherDocument>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await _context.TeacherDocuments.AsNoTracking()
			.Where(d => d.TeacherId == teacherId)
			.OrderByDescending(d => d.UploadedAt)
			.ToListAsync(cancellationToken);
	}

	public async Task<IReadOnlyList<TeacherDocument>> GetPendingAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return await _context.TeacherDocuments.AsNoTracking()
			.Where(d => d.Status == DocumentReviewStatus.Pending)
			.OrderBy(d => d.UploadedAt)
			.ToListAsync(cancellationToken);
	}
}
