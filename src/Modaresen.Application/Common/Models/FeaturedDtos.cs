using System;

namespace Modaresen.Application.Common.Models;

public record FeaturedPlanDto(
	Guid Id,
	string Name,
	decimal Price,
	int DurationDays,
	string Grants,
	bool IsActive,
	int SortOrder);

public record MySubscriptionDto(
	Guid Id,
	string PlanName,
	decimal PricePaid,
	string Status,
	string PaymentReference,
	string Note,
	DateTimeOffset CreatedAt,
	DateTimeOffset? ActivatedAt,
	DateTimeOffset? ExpiresAt,
	bool IsActiveNow);

public record AdminSubscriptionRowDto(
	Guid Id,
	Guid TeacherId,
	string TeacherName,
	string TeacherSlug,
	string PlanName,
	decimal PricePaid,
	string Status,
	string PaymentReference,
	string Note,
	DateTimeOffset CreatedAt,
	DateTimeOffset? ActivatedAt,
	DateTimeOffset? ExpiresAt);
