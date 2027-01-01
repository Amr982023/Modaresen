using System.Collections.Generic;

namespace Modaresen.Application.Common.Models;

public record TeacherProfileDto(string Slug, string Name, string Headline, string PhotoUrl, string CoverUrl, bool Verified, double Rating, int ReviewCount, int ConfirmedSessions, bool AvailableNow, string HomeAreaName, IReadOnlyList<string> Areas, IReadOnlyList<string> Modes, IReadOnlyList<string> Bio, IReadOnlyList<PriceDto> Prices, IReadOnlyList<VerificationDto> Verification, IReadOnlyList<ReviewDto> Reviews, string? PhoneNumber, bool PhoneIsPublic, IReadOnlyList<VideoDto> Videos, bool Featured = false);
