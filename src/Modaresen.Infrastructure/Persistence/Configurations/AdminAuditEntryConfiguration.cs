using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class AdminAuditEntryConfiguration : IEntityTypeConfiguration<AdminAuditEntry>
{
	public void Configure(EntityTypeBuilder<AdminAuditEntry> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<AdminAuditEntry>(builder, "AdminAudit");
		builder.HasKey((Expression<Func<AdminAuditEntry, object>>)((AdminAuditEntry a) => a.Id));
		builder.Property<string>((Expression<Func<AdminAuditEntry, string>>)((AdminAuditEntry a) => a.AdminEmail)).HasMaxLength(200);
		builder.Property<string>((Expression<Func<AdminAuditEntry, string>>)((AdminAuditEntry a) => a.Action)).HasMaxLength(60);
		builder.Property<string>((Expression<Func<AdminAuditEntry, string>>)((AdminAuditEntry a) => a.EntityType)).HasMaxLength(60);
		builder.Property<string>((Expression<Func<AdminAuditEntry, string>>)((AdminAuditEntry a) => a.EntityId)).HasMaxLength(80);
		builder.Property<string>((Expression<Func<AdminAuditEntry, string>>)((AdminAuditEntry a) => a.Detail)).HasMaxLength(500);
		builder.Property<DateTimeOffset>((Expression<Func<AdminAuditEntry, DateTimeOffset>>)((AdminAuditEntry a) => a.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<AdminAuditEntry, object>>)((AdminAuditEntry a) => a.CreatedAt));
	}
}
