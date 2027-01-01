using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminFees;

public record GetAdminFeesQuery(string? Period, string? Status, string? Q) : IRequest<IReadOnlyList<AdminFeeRowDto>>, IBaseRequest;
