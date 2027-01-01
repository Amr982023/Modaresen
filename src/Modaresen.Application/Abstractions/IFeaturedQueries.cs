using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Abstractions;

public interface IFeaturedQueries
{
	Task<IReadOnlyList<AdminSubscriptionRowDto>> GetAdminSubscriptionsAsync(CancellationToken cancellationToken = default(CancellationToken));
}
