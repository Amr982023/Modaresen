using System;
using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

/// <summary>
/// One document a teacher uploads to prove something about himself. The file itself never sits
/// under the public web root; only an admin can fetch it, and only through the API.
/// </summary>
public class TeacherDocument : IConcurrencyGuarded
{
	public Guid Id { get; private set; }

	public Guid TeacherId { get; private set; }

	public VerificationKind Kind { get; private set; }

	public string OriginalName { get; private set; } = string.Empty;

	/// <summary>The random name the file was stored under. The original name is only for display.</summary>
	public string StoredName { get; private set; } = string.Empty;

	public string ContentType { get; private set; } = string.Empty;

	public long SizeBytes { get; private set; }

	public DocumentReviewStatus Status { get; private set; }

	public DateTimeOffset UploadedAt { get; private set; }

	public DateTimeOffset? ReviewedAt { get; private set; }

	public string ReviewNote { get; private set; } = string.Empty;

	public Guid RowVersion { get; set; } = Guid.NewGuid();

	private TeacherDocument()
	{
	}

	public static TeacherDocument Create(Guid teacherId, VerificationKind kind, string originalName, string storedName, string contentType, long sizeBytes)
	{
		if (teacherId == Guid.Empty)
		{
			throw new DomainException("teacher is required");
		}
		if (string.IsNullOrWhiteSpace(storedName))
		{
			throw new DomainException("the stored file name is required");
		}
		return new TeacherDocument
		{
			Id = Guid.NewGuid(),
			TeacherId = teacherId,
			Kind = kind,
			OriginalName = (originalName ?? string.Empty).Trim(),
			StoredName = storedName,
			ContentType = contentType ?? "application/octet-stream",
			SizeBytes = sizeBytes,
			Status = DocumentReviewStatus.Pending,
			UploadedAt = DateTimeOffset.UtcNow
		};
	}

	public void Review(bool approved, string note)
	{
		if (Status != DocumentReviewStatus.Pending)
		{
			throw new DomainException("this document was already reviewed");
		}
		Status = approved ? DocumentReviewStatus.Approved : DocumentReviewStatus.Rejected;
		ReviewNote = (note ?? string.Empty).Trim();
		ReviewedAt = DateTimeOffset.UtcNow;
	}
}
