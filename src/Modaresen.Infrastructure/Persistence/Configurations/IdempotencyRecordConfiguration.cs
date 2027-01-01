using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
	public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<IdempotencyRecord>(builder, "IdempotencyRecords");
		builder.HasKey((Expression<Func<IdempotencyRecord, object>>)((IdempotencyRecord r) => r.Key));
		builder.Property<string>((Expression<Func<IdempotencyRecord, string>>)((IdempotencyRecord r) => r.Key)).HasMaxLength(100);
		builder.Property<string>((Expression<Func<IdempotencyRecord, string>>)((IdempotencyRecord r) => r.Method)).HasMaxLength(10);
		builder.Property<string>((Expression<Func<IdempotencyRecord, string>>)((IdempotencyRecord r) => r.Path)).HasMaxLength(300);
		RelationalPropertyBuilderExtensions.HasColumnType<string>(builder.Property<string>((Expression<Func<IdempotencyRecord, string>>)((IdempotencyRecord r) => r.ResponseBody)), "text");
		builder.Property<DateTimeOffset>((Expression<Func<IdempotencyRecord, DateTimeOffset>>)((IdempotencyRecord r) => r.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<IdempotencyRecord, object>>)((IdempotencyRecord r) => r.CreatedAt));
	}
}
