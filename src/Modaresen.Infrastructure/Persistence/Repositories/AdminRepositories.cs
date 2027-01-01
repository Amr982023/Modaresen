using Microsoft.EntityFrameworkCore;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly ModaresenDbContext _context;

    public AdminUserRepository(ModaresenDbContext context) => _context = context;

    public Task<AdminUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _context.AdminUsers.FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.AdminUsers.CountAsync(cancellationToken);

    public async Task AddAsync(AdminUser user, CancellationToken cancellationToken = default) =>
        await _context.AdminUsers.AddAsync(user, cancellationToken);
}

public class FeeRepository : IFeeRepository
{
    private readonly ModaresenDbContext _context;

    public FeeRepository(ModaresenDbContext context) => _context = context;

    public Task<FeeCharge?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.FeeCharges.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public Task<FeeCharge?> GetForTeacherAsync(Guid teacherId, string periodLabel, CancellationToken cancellationToken = default) =>
        _context.FeeCharges.FirstOrDefaultAsync(f => f.TeacherId == teacherId && f.PeriodLabel == periodLabel, cancellationToken);

    public Task<bool> AnyForPeriodAsync(string periodLabel, CancellationToken cancellationToken = default) =>
        _context.FeeCharges.AnyAsync(f => f.PeriodLabel == periodLabel, cancellationToken);

    public async Task<IReadOnlyList<FeeCharge>> GetByTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default) =>
        await _context.FeeCharges.AsNoTracking()
            .Where(f => f.TeacherId == teacherId)
            .OrderByDescending(f => f.PeriodLabel)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(FeeCharge charge, CancellationToken cancellationToken = default) =>
        await _context.FeeCharges.AddAsync(charge, cancellationToken);

    public async Task AddRangeAsync(IEnumerable<FeeCharge> charges, CancellationToken cancellationToken = default) =>
        await _context.FeeCharges.AddRangeAsync(charges, cancellationToken);
}

public class BlockedIpRepository : IBlockedIpRepository
{
    private readonly ModaresenDbContext _context;

    public BlockedIpRepository(ModaresenDbContext context) => _context = context;

    public Task<BlockedIp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.BlockedIps.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<BlockedIp?> GetByAddressAsync(string ipAddress, CancellationToken cancellationToken = default) =>
        _context.BlockedIps.FirstOrDefaultAsync(b => b.IpAddress == ipAddress, cancellationToken);

    public async Task<IReadOnlyList<BlockedIp>> ListAsync(CancellationToken cancellationToken = default) =>
        await _context.BlockedIps.AsNoTracking().OrderByDescending(b => b.CreatedAt).ToListAsync(cancellationToken);

    public async Task AddAsync(BlockedIp entry, CancellationToken cancellationToken = default) =>
        await _context.BlockedIps.AddAsync(entry, cancellationToken);

    public void Remove(BlockedIp entry) => _context.BlockedIps.Remove(entry);
}

public class AdminAuditRepository : IAdminAuditRepository
{
    private readonly ModaresenDbContext _context;

    public AdminAuditRepository(ModaresenDbContext context) => _context = context;

    public async Task AddAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default) =>
        await _context.AdminAudit.AddAsync(entry, cancellationToken);

    public async Task<IReadOnlyList<AdminAuditEntry>> RecentAsync(int take, CancellationToken cancellationToken = default) =>
        await _context.AdminAudit.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
}
