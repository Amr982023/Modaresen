using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
	public void Configure(EntityTypeBuilder<Grade> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<Grade>(builder, "Grades");
		builder.HasKey((Expression<Func<Grade, object>>)((Grade g) => g.Id));
		builder.Property<string>((Expression<Func<Grade, string>>)((Grade g) => g.Name)).HasMaxLength(120).IsRequired(true);
		builder.Property<string>((Expression<Func<Grade, string>>)((Grade g) => g.Slug)).HasMaxLength(60).IsRequired(true);
		builder.Property<string>((Expression<Func<Grade, string>>)((Grade g) => g.Stage)).HasMaxLength(30).IsRequired(true);
		builder.HasIndex((Expression<Func<Grade, object>>)((Grade g) => g.Slug)).IsUnique(true);
	}
}
