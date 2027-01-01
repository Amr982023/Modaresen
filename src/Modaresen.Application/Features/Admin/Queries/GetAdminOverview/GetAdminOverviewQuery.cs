using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminOverview;

public record GetAdminOverviewQuery : IRequest<AdminOverviewDto>, IBaseRequest;
