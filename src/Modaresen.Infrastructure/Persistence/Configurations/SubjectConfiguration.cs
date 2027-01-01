using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modaresen.Domain.Entities;

namespace Modaresen.Infrastructure.Persistence.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
	public void Configure(EntityTypeBuilder<Subject> builder)
	{
		RelationalEntityTypeBuilderExtensions.ToTable<Subject>(builder, "Subjects");
		builder.HasKey((Expression<Func<Subject, object>>)((Subject s) => s.Id));
		builder.Property<string>((Expression<Func<Subject, string>>)((Subject s) => s.Name)).HasMaxLength(120).IsRequired(true);
		builder.Property<string>((Expression<Func<Subject, string>>)((Subject s) => s.Slug)).HasMaxLength(60).IsRequired(true);
		builder.HasIndex((Expression<Func<Subject, object>>)((Subject s) => s.Slug)).IsUnique(true);
	}
}
