using System;
using System.Collections.Generic;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.TeacherAccounts.Queries.GetMyDocuments;

public record GetMyDocumentsQuery(Guid TeacherAccountId) : IRequest<IReadOnlyList<MyDocumentDto>>, IBaseRequest;
