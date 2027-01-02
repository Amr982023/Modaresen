using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence;

public class TeacherQueries : ITeacherQueries
{
	private readonly ModaresenDbContext _db;

	public TeacherQueries(ModaresenDbContext db)
	{
		_db = db;
	}

	public async Task<IReadOnlyList<MyTeacherRequestRowDto>> GetMyRequestsAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken))
	{
		var rows = await (
			from r in _db.ContactRequests.AsNoTracking()
			where r.TeacherId == teacherId
			join s in _db.Subjects on r.SubjectId equals s.Id
			join g in _db.Grades on r.GradeId equals g.Id
			join a in _db.Areas on r.AreaId equals a.Id
			orderby r.CreatedAt descending
			select new
			{
				r.Id,
				r.StudentName,
				SubjectName = s.Name,
				GradeName = g.Name,
				AreaName = a.Name,
				r.Mode,
				r.Status,
				r.CreatedAt,
				r.AcceptedAt,
				r.ConfirmedAt,
				r.StudentConfirmedAt,
				r.TeacherConfirmedAt
			}).ToListAsync(cancellationToken);

		return rows.Select(r => new MyTeacherRequestRowDto(
			r.Id,
			r.StudentName,
			r.SubjectName,
			r.GradeName,
			r.AreaName,
			r.Mode == SessionMode.Online ? "أونلاين" : "حضوري",
			r.Status.ToString(),
			r.CreatedAt,
			r.AcceptedAt,
			r.ConfirmedAt,
			r.StudentConfirmedAt != null,
			r.TeacherConfirmedAt != null)).ToList();
	}
}
