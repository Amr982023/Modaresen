using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Domain.Entities;

namespace Modaresen.Domain.Abstractions;

public interface IFeaturedRepository
{
	Task<IReadOnlyList<FeaturedPlan>> GetPlansAsync(bool activeOnly, CancellationToken cancellationToken = default(CancellationToken));

	Task<FeaturedPlan?> GetPlanAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task AddPlanAsync(FeaturedPlan plan, CancellationToken cancellationToken = default(CancellationToken));

	Task<TeacherSubscription?> GetLatestForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));

	Task<TeacherSubscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<TeacherSubscription>> GetSubscriptionsAsync(Guid? teacherId, CancellationToken cancellationToken = default(CancellationToken));

	Task AddSubscriptionAsync(TeacherSubscription subscription, CancellationToken cancellationToken = default(CancellationToken));

	/// <summary>Teachers whose subscription is active right now, for the badge and the ordering boost.</summary>
	Task<IReadOnlyList<Guid>> ActiveTeacherIdsAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> IsActiveAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));
}
