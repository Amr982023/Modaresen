using System;

namespace Modaresen.Application.Common.Models;

public record MyDocumentDto(Guid Id, int Kind, string KindName, string OriginalName, long SizeBytes, string Status, string ReviewNote, DateTimeOffset UploadedAt, DateTimeOffset? ReviewedAt);

public record DocumentQueueRowDto(Guid Id, Guid TeacherId, string TeacherName, string TeacherSlug, int Kind, string KindName, string OriginalName, string ContentType, long SizeBytes, DateTimeOffset UploadedAt);
