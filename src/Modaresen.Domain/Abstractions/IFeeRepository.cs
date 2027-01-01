using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IFeeRepository
{
    Task<FeeCharge?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FeeCharge?> GetForTeacherAsync(Guid teacherId, string periodLabel, CancellationToken cancellationToken = default);
    Task<bool> AnyForPeriodAsync(string periodLabel, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FeeCharge>> GetByTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default);
    Task AddAsync(FeeCharge charge, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<FeeCharge> charges, CancellationToken cancellationToken = default);
}
