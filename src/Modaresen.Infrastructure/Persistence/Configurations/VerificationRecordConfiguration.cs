using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class VerificationRecordConfiguration : IEntityTypeConfiguration<VerificationRecord>
{
	public void Configure(EntityTypeBuilder<VerificationRecord> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<VerificationRecord>(builder, "VerificationRecords");
		builder.HasKey((Expression<Func<VerificationRecord, object>>)((VerificationRecord v) => v.Id));
		builder.Property<VerificationKind>((Expression<Func<VerificationRecord, VerificationKind>>)((VerificationRecord v) => v.Kind)).HasConversion<int>();
		builder.Property<string>((Expression<Func<VerificationRecord, string>>)((VerificationRecord v) => v.Detail)).HasMaxLength(300);
		builder.Property<DateTimeOffset>((Expression<Func<VerificationRecord, DateTimeOffset>>)((VerificationRecord v) => v.VerifiedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<VerificationRecord, object>>)((VerificationRecord v) => new { v.TeacherId, v.Kind })).IsUnique(true);
	}
}
