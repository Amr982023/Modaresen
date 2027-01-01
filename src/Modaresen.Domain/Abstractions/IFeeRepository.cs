using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IFeeRepository
{
	Task<FeeCharge?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<FeeCharge?> GetForTeacherAsync(Guid teacherId, string periodLabel, CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> AnyForPeriodAsync(string periodLabel, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<FeeCharge>> GetByTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(FeeCharge charge, CancellationToken cancellationToken = default(CancellationToken));

	Task AddRangeAsync(IEnumerable<FeeCharge> charges, CancellationToken cancellationToken = default(CancellationToken));
}
