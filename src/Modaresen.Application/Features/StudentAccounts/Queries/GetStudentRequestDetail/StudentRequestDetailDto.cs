using System;

namespace Modaresen.Application.Features.StudentAccounts.Queries.GetStudentRequestDetail;

public record StudentRequestDetailDto(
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
