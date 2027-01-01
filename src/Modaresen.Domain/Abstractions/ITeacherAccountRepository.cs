using System;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface ITeacherAccountRepository
{
	Task<TeacherAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<TeacherAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken));

	Task<TeacherAccount?> GetByTeacherIdAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(TeacherAccount account, CancellationToken cancellationToken = default(CancellationToken));
}
