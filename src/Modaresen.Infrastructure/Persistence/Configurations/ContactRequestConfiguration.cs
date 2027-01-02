using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class ContactRequestConfiguration : IEntityTypeConfiguration<ContactRequest>
{
	public void Configure(EntityTypeBuilder<ContactRequest> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<ContactRequest>(builder, "ContactRequests");
		builder.HasKey((Expression<Func<ContactRequest, object>>)((ContactRequest r) => r.Id));
		builder.Property<string>((Expression<Func<ContactRequest, string>>)((ContactRequest r) => r.StudentName)).HasMaxLength(120).IsRequired(true);
		builder.Property<ContactRequestStatus>((Expression<Func<ContactRequest, ContactRequestStatus>>)((ContactRequest r) => r.Status)).HasConversion<int>();
		builder.Property<DateTimeOffset>((Expression<Func<ContactRequest, DateTimeOffset>>)((ContactRequest r) => r.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.Property<DateTimeOffset?>((Expression<Func<ContactRequest, DateTimeOffset?>>)((ContactRequest r) => r.AcceptedAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.Property<DateTimeOffset?>((Expression<Func<ContactRequest, DateTimeOffset?>>)((ContactRequest r) => r.StudentConfirmedAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.Property<DateTimeOffset?>((Expression<Func<ContactRequest, DateTimeOffset?>>)((ContactRequest r) => r.TeacherConfirmedAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.Property<DateTimeOffset?>((Expression<Func<ContactRequest, DateTimeOffset?>>)((ContactRequest r) => r.ConfirmedAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.Property<DateTimeOffset?>((Expression<Func<ContactRequest, DateTimeOffset?>>)((ContactRequest r) => r.ClosedAt)).HasConversion<DateTime?>((Expression<Func<DateTimeOffset?, DateTime?>>)((DateTimeOffset? v) => v.HasValue ? ((DateTime?)v.Value.UtcDateTime) : ((DateTime?)null)), (Expression<Func<DateTime?, DateTimeOffset?>>)((DateTime? v) => v.HasValue ? ((DateTimeOffset?)new DateTimeOffset(v.Value, TimeSpan.Zero)) : ((DateTimeOffset?)null)));
		builder.HasIndex((Expression<Func<ContactRequest, object>>)((ContactRequest r) => new { r.TeacherId, r.StudentUserId, r.Status }));
		builder.HasIndex((Expression<Func<ContactRequest, object>>)((ContactRequest r) => new { r.StudentUserId, r.Status }));
		builder.HasOne<Teacher>((Expression<Func<ContactRequest, Teacher>>)null).WithMany((string)null).HasForeignKey((Expression<Func<ContactRequest, object>>)((ContactRequest r) => r.TeacherId))
			.OnDelete((DeleteBehavior)3);
	}
}
