using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class TeacherVideoRepository : ITeacherVideoRepository
{
	private readonly ModaresenDbContext _context;

	public TeacherVideoRepository(ModaresenDbContext context)
	{
		_context = context;
	}

	public async Task<Guid?> GetTeacherIdAsync(Guid videoId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return (await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<TeacherVideo>(EntityFrameworkQueryableExtensions.AsNoTracking<TeacherVideo>((IQueryable<TeacherVideo>)_context.TeacherVideos), (Expression<Func<TeacherVideo, bool>>)((TeacherVideo v) => v.Id == videoId), cancellationToken))?.TeacherId;
	}
}
