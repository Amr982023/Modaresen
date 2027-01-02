using System;
using MediatR;

namespace Modaresen.Application.Features.Admin.Commands.ReviewDocument;

public record ReviewDocumentCommand(Guid DocumentId, bool Approved, string Note, string ReviewedBy) : IRequest<bool>, IBaseRequest;
