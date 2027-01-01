using System.Collections.Generic;

namespace Modaresen.Application.Common.Models;

public record AdminOverviewDto(int TeachersTotal, int TeachersActive, int TeachersHidden, int TeachersVerified, int TeachersDeleted, int ReviewsTotal, double RatingAverage, int RequestsTotal, int RequestsPending, int RequestsAccepted, int RequestsConfirmed, int RequestsClosed, int FeesCharged, int FeesPaid, int FeesUnpaid, int FeesWaived, decimal FeesCollected, decimal FeesOutstanding, string CurrentPeriod, decimal CurrentPeriodAmount, int BlockedIps, IReadOnlyList<AdminActivityDto> RecentActivity);
