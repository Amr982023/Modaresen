using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminLookups;

public record GetAdminLookupsQuery : IRequest<AdminLookupsDto>, IBaseRequest;
