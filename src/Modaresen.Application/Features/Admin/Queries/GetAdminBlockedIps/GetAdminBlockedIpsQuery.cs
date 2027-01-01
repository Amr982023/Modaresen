using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminBlockedIps;

public record GetAdminBlockedIpsQuery : IRequest<IReadOnlyList<AdminBlockedIpDto>>, IBaseRequest;
