using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class FeaturedPlanConfiguration : IEntityTypeConfiguration<FeaturedPlan>
{
	public void Configure(EntityTypeBuilder<FeaturedPlan> builder)
	{
		builder.ToTable("FeaturedPlans");
		builder.HasKey(p => p.Id);
		builder.Property(p => p.Name).HasMaxLength(120).IsRequired();
		builder.Property(p => p.Price).HasPrecision(18, 2);
		builder.Property(p => p.Grants).HasMaxLength(500);
		builder.Property(p => p.CreatedAt).HasConversion(
			v => v.UtcDateTime,
			v => new DateTimeOffset(v, TimeSpan.Zero));
		builder.HasIndex(p => new { p.IsActive, p.SortOrder });
	}
}
