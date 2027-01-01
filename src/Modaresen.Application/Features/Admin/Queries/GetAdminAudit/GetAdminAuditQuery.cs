using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminAudit;

public record GetAdminAuditQuery(int Take) : IRequest<IReadOnlyList<AdminAuditRowDto>>, IBaseRequest;
