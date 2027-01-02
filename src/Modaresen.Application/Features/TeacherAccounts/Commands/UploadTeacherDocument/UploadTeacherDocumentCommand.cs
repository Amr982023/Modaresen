using System;
using System.IO;
using MediatR;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UploadTeacherDocument;

public record UploadTeacherDocumentCommand(Guid TeacherAccountId, VerificationKind Kind, string OriginalName, string ContentType, long SizeBytes, Stream Content) : IRequest<Guid>, IBaseRequest;
