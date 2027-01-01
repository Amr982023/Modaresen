using System;
using System.Collections.Generic;

namespace Modaresen.Application.Common.Models;

public record AdminTeacherDetailDto(Guid Id, string Slug, string Name, string Headline, string Bio, int YearsExperience, bool AvailableNow, int HomeAreaId, bool IsActive, bool IsDeleted, bool IsVerified, string PhotoUrl, IReadOnlyList<AdminVerificationDto> Verifications, IReadOnlyList<AdminPriceDto> Prices, string PhoneNumber, string PhoneVisibility, string PublicationStatus, string RejectionReason, IReadOnlyList<AdminVideoDto> Videos);
