using System;
using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

/// <summary>
/// One purchase of a featured plan by one teacher. The plan's name, price and duration are
/// copied onto the row, so changing a plan later never rewrites what somebody already paid.
/// </summary>
public class TeacherSubscription : IConcurrencyGuarded
{
	public Guid Id { get; private set; }

	public Guid TeacherId { get; private set; }

	public Guid PlanId { get; private set; }

	public string PlanName { get; private set; } = string.Empty;

	public decimal PricePaid { get; private set; }

	public int DurationDays { get; private set; }

	public SubscriptionStatus Status { get; private set; }

	/// <summary>The Vodafone Cash reference the teacher sends with the transfer.</summary>
	public string PaymentReference { get; private set; } = string.Empty;

	public string Note { get; private set; } = string.Empty;

	public DateTimeOffset CreatedAt { get; private set; }

	public DateTimeOffset? ActivatedAt { get; private set; }

	public DateTimeOffset? ExpiresAt { get; private set; }

	public string ConfirmedBy { get; private set; } = string.Empty;

	public Guid RowVersion { get; set; } = Guid.NewGuid();

	public bool IsActive(DateTimeOffset now)
	{
		return Status == SubscriptionStatus.Active && ExpiresAt.HasValue && ExpiresAt.Value > now;
	}

	private TeacherSubscription()
	{
	}

	public static TeacherSubscription Request(Teacher teacher, FeaturedPlan plan, string paymentReference)
	{
		if (teacher == null)
		{
			throw new DomainException("teacher is required");
		}
		if (plan == null)
		{
			throw new DomainException("plan is required");
		}
		if (string.IsNullOrWhiteSpace(paymentReference))
		{
			throw new DomainException("اكتب رقم عملية فودافون كاش");
		}
		return new TeacherSubscription
		{
			Id = Guid.NewGuid(),
			TeacherId = teacher.Id,
			PlanId = plan.Id,
			PlanName = plan.Name,
			PricePaid = plan.Price,
			DurationDays = plan.DurationDays,
			Status = SubscriptionStatus.PendingPayment,
			PaymentReference = paymentReference.Trim(),
			CreatedAt = DateTimeOffset.UtcNow
		};
	}

	/// <summary>An admin recording a subscription they took the money for in person.</summary>
	public static TeacherSubscription Grant(Teacher teacher, FeaturedPlan plan, string note, string adminEmail)
	{
		TeacherSubscription subscription = Request(teacher, plan, "دفع يدوي");
		subscription.Note = note ?? string.Empty;
		subscription.Activate(adminEmail);
		return subscription;
	}

	public void Activate(string adminEmail)
	{
		Status = SubscriptionStatus.Active;
		ActivatedAt = DateTimeOffset.UtcNow;
		ExpiresAt = ActivatedAt.Value.AddDays(DurationDays);
		ConfirmedBy = adminEmail ?? string.Empty;
	}

	public void Reject(string reason, string adminEmail)
	{
		Status = SubscriptionStatus.Rejected;
		Note = reason ?? string.Empty;
		ConfirmedBy = adminEmail ?? string.Empty;
	}

	public void Cancel()
	{
		Status = SubscriptionStatus.Cancelled;
	}

	public void Expire()
	{
		Status = SubscriptionStatus.Expired;
	}

	public void SetNote(string note)
	{
		Note = note ?? string.Empty;
	}
}
