using System;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IStudentAccountRepository
{
	Task<StudentAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<StudentAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(StudentAccount account, CancellationToken cancellationToken = default(CancellationToken));

	Task<StudentHistoryRow?> GetHistoryAsync(Guid accountId, CancellationToken cancellationToken = default(CancellationToken));

	Task<StudentRequestDetailRow?> GetRequestDetailAsync(Guid accountId, Guid requestId, CancellationToken cancellationToken = default(CancellationToken));
}
