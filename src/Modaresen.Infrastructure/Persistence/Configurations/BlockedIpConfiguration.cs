using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class BlockedIpConfiguration : IEntityTypeConfiguration<BlockedIp>
{
	public void Configure(EntityTypeBuilder<BlockedIp> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<BlockedIp>(builder, "BlockedIps");
		builder.HasKey((Expression<Func<BlockedIp, object>>)((BlockedIp b) => b.Id));
		builder.Property<string>((Expression<Func<BlockedIp, string>>)((BlockedIp b) => b.IpAddress)).HasMaxLength(64).IsRequired(true);
		builder.Property<string>((Expression<Func<BlockedIp, string>>)((BlockedIp b) => b.Reason)).HasMaxLength(300);
		builder.Property<string>((Expression<Func<BlockedIp, string>>)((BlockedIp b) => b.CreatedBy)).HasMaxLength(200);
		builder.Property<DateTimeOffset>((Expression<Func<BlockedIp, DateTimeOffset>>)((BlockedIp b) => b.CreatedAt)).HasConversion<DateTime>((Expression<Func<DateTimeOffset, DateTime>>)((DateTimeOffset v) => v.UtcDateTime), (Expression<Func<DateTime, DateTimeOffset>>)((DateTime v) => new DateTimeOffset(v, TimeSpan.Zero)));
		builder.HasIndex((Expression<Func<BlockedIp, object>>)((BlockedIp b) => b.IpAddress)).IsUnique(true);
	}
}
