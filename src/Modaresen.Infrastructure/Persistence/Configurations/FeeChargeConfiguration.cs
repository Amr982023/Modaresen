using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class FeeChargeConfiguration : IEntityTypeConfiguration<FeeCharge>
{
	public void Configure(EntityTypeBuilder<FeeCharge> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<FeeCharge>(builder, "FeeCharges");
		builder.HasKey((Expression<Func<FeeCharge, object>>)((FeeCharge f) => f.Id));
		builder.Property<string>((Expression<Func<FeeCharge, string>>)((FeeCharge f) => f.PeriodLabel)).HasMaxLength(20).IsRequired(true);
		builder.Property<decimal>((Expression<Func<FeeCharge, decimal>>)((FeeCharge f) => f.Amount)).HasPrecision(18, 2);
		builder.Property<FeeStatus>((Expression<Func<FeeCharge, FeeStatus>>)((FeeCharge f) => f.Status)).HasConversion<int>();
		builder.Property<string>((Expression<Func<FeeCharge, string>>)((FeeCharge f) => f.Note)).HasMaxLength(500);
		builder.Property<DateTimeOffset>((Expression<Func<FeeCharge, DateTimeOffset>>)((FeeCharge f) => f.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.Property<DateTimeOffset?>((Expression<Func<FeeCharge, DateTimeOffset?>>)((FeeCharge f) => f.DueAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.Property<DateTimeOffset?>((Expression<Func<FeeCharge, DateTimeOffset?>>)((FeeCharge f) => f.PaidAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.HasIndex((Expression<Func<FeeCharge, object>>)((FeeCharge f) => new { f.TeacherId, f.PeriodLabel })).IsUnique(true);
		builder.HasIndex((Expression<Func<FeeCharge, object>>)((FeeCharge f) => new { f.PeriodLabel, f.Status }));
		builder.HasOne<Teacher>((Expression<Func<FeeCharge, Teacher>>)((FeeCharge f) => f.Teacher)).WithMany((string)null).HasForeignKey((Expression<Func<FeeCharge, object>>)((FeeCharge f) => f.TeacherId))
			.OnDelete((DeleteBehavior)3);
	}
}
