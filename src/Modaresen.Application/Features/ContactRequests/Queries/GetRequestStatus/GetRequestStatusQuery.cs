using System;
using MediatR;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.ContactRequests.Queries.GetRequestStatus;

public record GetRequestStatusQuery(Guid RequestId) : IRequest<ContactRequestStatusRow?>, IBaseRequest;
