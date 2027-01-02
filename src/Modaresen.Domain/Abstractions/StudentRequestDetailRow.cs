using System;

namespace Modaresen.Domain.Abstractions;

/// <summary>Everything the student is allowed to see about one of his own requests.</summary>
public record StudentRequestDetailRow(
	Guid Id,
	string TeacherName,
	string TeacherSlug,
	string TeacherHeadline,
	string SubjectName,
	string GradeName,
	string AreaName,
	string ModeName,
	string Status,
	DateTimeOffset CreatedAt,
	DateTimeOffset? AcceptedAt,
	DateTimeOffset? ConfirmedAt,
	bool StudentConfirmed,
	bool TeacherConfirmed,
	bool CanReview,
	bool HasReview,
	string? TeacherPhone,
	int? ReviewScore,
	string? ReviewText,
	DateTimeOffset? ReviewCreatedAt);
