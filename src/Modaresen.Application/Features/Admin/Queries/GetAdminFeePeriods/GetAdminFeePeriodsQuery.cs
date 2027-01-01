using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminFeePeriods;

public record GetAdminFeePeriodsQuery : IRequest<IReadOnlyList<AdminFeePeriodDto>>, IBaseRequest;
