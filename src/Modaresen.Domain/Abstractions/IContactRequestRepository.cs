using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IContactRequestRepository : IRepository<ContactRequest>
{
	Task<ContactRequestStatusRow?> GetStatusAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<ContactRequest?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<ContactRequest?> GetOpenForStudentAsync(Guid teacherId, Guid studentUserId, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<ContactRequest>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));
}
