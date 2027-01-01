using System;

namespace Modaresen.Application.Common.Models;

public record AdminTeacherRowDto(Guid Id, string Slug, string Name, string Headline, string PhotoUrl, bool IsActive, bool IsDeleted, bool IsVerified, double Rating, int ReviewCount, int ConfirmedSessions, string HomeArea, int YearsExperience, bool AvailableNow, decimal? MinPrice, int PriceCount, DateTimeOffset CreatedAt, string FeeStatus, decimal? FeeAmount, string? FeePeriod, string PublicationStatus, string RejectionReason, string PhoneNumber, string PhoneVisibility);
