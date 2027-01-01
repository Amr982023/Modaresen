using System;
using Modaresen.Domain.Common;

namespace Modaresen.Domain.Entities;

/// <summary>
/// A paid package the admin defines. Nothing about the price or the duration is in code:
/// the plan row carries both, and a subscription copies them at purchase time.
/// </summary>
public class FeaturedPlan : IConcurrencyGuarded
{
	public Guid Id { get; private set; }

	public string Name { get; private set; } = string.Empty;

	public decimal Price { get; private set; }

	public int DurationDays { get; private set; }

	/// <summary>What the package gives, in the admin's own words. Shown to the teacher as written.</summary>
	public string Grants { get; private set; } = string.Empty;

	public bool IsActive { get; private set; } = true;

	public int SortOrder { get; private set; }

	public DateTimeOffset CreatedAt { get; private set; }

	public Guid RowVersion { get; set; } = Guid.NewGuid();

	private FeaturedPlan()
	{
	}

	public static FeaturedPlan Create(string name, decimal price, int durationDays, string grants, int sortOrder)
	{
		FeaturedPlan plan = new FeaturedPlan
		{
			Id = Guid.NewGuid(),
			CreatedAt = DateTimeOffset.UtcNow
		};
		plan.Update(name, price, durationDays, grants, sortOrder);
		return plan;
	}

	public void Update(string name, decimal price, int durationDays, string grants, int sortOrder)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new DomainException("اسم الباقة مطلوب");
		}
		if (price < 0m)
		{
			throw new DomainException("السعر لا يكون سالب");
		}
		if (durationDays <= 0 || durationDays > 3650)
		{
			throw new DomainException("مدة الباقة بالأيام لازم تكون بين 1 و3650");
		}
		Name = name.Trim();
		Price = price;
		DurationDays = durationDays;
		Grants = grants ?? string.Empty;
		SortOrder = sortOrder;
	}

	public void Activate()
	{
		IsActive = true;
	}

	public void Deactivate()
	{
		IsActive = false;
	}
}
