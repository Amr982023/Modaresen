namespace Modaresen.Domain.Enums;

/// <summary>Where a teacher stands on one fee period. Overdue is derived, never stored.</summary>
public enum FeeStatus
{
    Due = 0,
    Paid = 1,
    Waived = 2
}
