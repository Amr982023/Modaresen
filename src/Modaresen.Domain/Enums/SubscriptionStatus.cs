namespace Modaresen.Domain.Enums;

/// <summary>
/// A featured subscription is paid by Vodafone Cash and confirmed by hand, so it starts as
/// PendingPayment and only an admin can move it to Active.
/// </summary>
public enum SubscriptionStatus
{
	PendingPayment,
	Active,
	Expired,
	Cancelled,
	Rejected
}
