using System;
using System.Collections.Generic;

namespace Modaresen.Application.Common.Models;

/// <summary>One price point as its owner sees it, with the names the UI needs.</summary>
public record MyTeacherPriceDto(
	int SubjectId, string SubjectName,
	int GradeId, string GradeName,
	int AreaId, string AreaName,
	int Mode, string ModeName,
	decimal PricePerHour);

public record MyTeacherVideoDto(Guid Id, string VideoId, string Title);

/// <summary>The teacher's own view of the profile. Nothing here is another teacher's data.</summary>
public record MyTeacherProfileDto(
	Guid TeacherId,
	string Slug,
	string Name,
	string Headline,
	string Bio,
	int YearsExperience,
	bool AvailableNow,
	string PhotoUrl,
	int HomeAreaId,
	string HomeAreaName,
	string Phone,
	string PhoneVisibility,
	string PublicationStatus,
	string RejectionReason,
	bool IsVerified,
	bool IsActive,
	double Rating,
	int ReviewCount,
	int ConfirmedSessions,
	IReadOnlyList<MyTeacherPriceDto> Prices,
	IReadOnlyList<MyTeacherVideoDto> Videos,
	bool EmailVerified,
	string Email);

public record MyTeacherRequestRowDto(
	Guid Id,
	string StudentName,
	string SubjectName,
	string GradeName,
	string AreaName,
	string ModeName,
	string Status,
	DateTimeOffset CreatedAt,
	DateTimeOffset? AcceptedAt,
	DateTimeOffset? ConfirmedAt,
	bool StudentConfirmed,
	bool TeacherConfirmed);
