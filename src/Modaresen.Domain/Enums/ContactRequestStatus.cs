namespace Modaresen.Domain.Enums;

/// <summary>
/// pending_teacher -> accepted -> confirmed. A review is only allowed in confirmed.
/// </summary>
public enum ContactRequestStatus
{
    PendingTeacher = 1,
    Accepted = 2,
    Confirmed = 3,
    Declined = 4,
    Cancelled = 5
}
