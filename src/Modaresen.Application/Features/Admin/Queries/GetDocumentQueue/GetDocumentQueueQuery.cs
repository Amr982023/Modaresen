using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetDocumentQueue;

public record GetDocumentQueueQuery : IRequest<IReadOnlyList<DocumentQueueRowDto>>, IBaseRequest;
