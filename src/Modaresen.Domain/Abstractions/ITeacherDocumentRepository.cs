using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface ITeacherDocumentRepository : IRepository<TeacherDocument>
{
	Task<IReadOnlyList<TeacherDocument>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<TeacherDocument>> GetPendingAsync(CancellationToken cancellationToken = default(CancellationToken));
}
