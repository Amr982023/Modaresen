using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

/// <summary>
/// One teacher's fee for one period. Applying a fee to all teachers writes one of these per teacher,
/// so "who paid" and "who still owes" are facts on a row, not a guess.
/// </summary>
public class FeeCharge
{
    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public Teacher? Teacher { get; private set; }
    public string PeriodLabel { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public FeeStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? DueAt { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public string Note { get; private set; } = string.Empty;

    private FeeCharge() { }

    public static FeeCharge Create(Guid teacherId, string periodLabel, decimal amount, DateTimeOffset? dueAt, string note = "")
    {
        if (teacherId == Guid.Empty) throw new DomainException("teacher is required");
        if (string.IsNullOrWhiteSpace(periodLabel)) throw new DomainException("period is required");
        if (amount <= 0) throw new DomainException("amount must be greater than zero");

        return new FeeCharge
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            PeriodLabel = periodLabel.Trim(),
            Amount = amount,
            Status = FeeStatus.Due,
            CreatedAt = DateTimeOffset.UtcNow,
            DueAt = dueAt,
            Note = note ?? string.Empty
        };
    }

    public void MarkPaid()
    {
        Status = FeeStatus.Paid;
        PaidAt = DateTimeOffset.UtcNow;
    }

    public void MarkUnpaid()
    {
        Status = FeeStatus.Due;
        PaidAt = null;
    }

    public void Waive()
    {
        Status = FeeStatus.Waived;
        PaidAt = null;
    }

    /// <summary>True when the fee is still owed and its due date has passed.</summary>
    public bool IsOverdue => Status == FeeStatus.Due && DueAt.HasValue && DueAt.Value < DateTimeOffset.UtcNow;
}
