using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UploadTeacherDocument;

public class UploadTeacherDocumentCommandHandler : IRequestHandler<UploadTeacherDocumentCommand, Guid>
{
	/// <summary>5 MB: enough for a photographed certificate, small enough for a shared host.</summary>
	public const long MaxBytes = 5L * 1024 * 1024;

	private readonly IUnitOfWork _unitOfWork;

	private readonly IDocumentStorage _storage;

	public UploadTeacherDocumentCommandHandler(IUnitOfWork unitOfWork, IDocumentStorage storage)
	{
		_unitOfWork = unitOfWork;
		_storage = storage;
	}

	public async Task<Guid> Handle(UploadTeacherDocumentCommand request, CancellationToken cancellationToken)
	{
		TeacherAccount account = (await _unitOfWork.TeacherAccounts.GetByIdAsync(request.TeacherAccountId, cancellationToken)) ?? throw new DomainException("الحساب مش موجود");
		if (request.SizeBytes <= 0)
		{
			throw new DomainException("الملف فاضي");
		}
		if (request.SizeBytes > MaxBytes)
		{
			throw new DomainException("أقصى حجم للملف 5 ميجا");
		}
		string extension = AllowedExtension(request.ContentType, request.OriginalName);
		if (!_storage.IsAvailable)
		{
			throw new DomainException("التخزين مش متظبط على السيرفر، كلّم الإدارة");
		}
		string storedName = await _storage.SaveAsync(request.Content, extension, cancellationToken);
		TeacherDocument document = TeacherDocument.Create(account.TeacherId, request.Kind, request.OriginalName, storedName, NormalizeContentType(request.ContentType), request.SizeBytes);
		await _unitOfWork.TeacherDocuments.AddAsync(document, cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return document.Id;
	}

	private static string NormalizeContentType(string contentType) => (contentType ?? string.Empty).Trim().ToLowerInvariant();

	private static string AllowedExtension(string contentType, string originalName)
	{
		string type = NormalizeContentType(contentType);
		string fromName = Path.GetExtension(originalName ?? string.Empty).ToLowerInvariant();
		return type switch
		{
			"application/pdf" => ".pdf",
			"image/jpeg" or "image/jpg" => ".jpg",
			"image/png" => ".png",
			_ => throw new DomainException("الملفات المسموحة: PDF أو صورة JPG أو PNG")
		};
	}
}
