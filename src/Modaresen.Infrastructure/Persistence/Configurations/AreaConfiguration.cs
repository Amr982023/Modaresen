using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class AreaConfiguration : IEntityTypeConfiguration<Area>
{
	public void Configure(EntityTypeBuilder<Area> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<Area>(builder, "Areas");
		builder.HasKey((Expression<Func<Area, object>>)((Area a) => a.Id));
		builder.Property<string>((Expression<Func<Area, string>>)((Area a) => a.Name)).HasMaxLength(120).IsRequired(true);
		builder.Property<string>((Expression<Func<Area, string>>)((Area a) => a.Slug)).HasMaxLength(60).IsRequired(true);
		builder.HasIndex((Expression<Func<Area, object>>)((Area a) => a.Slug)).IsUnique(true);
	}
}
