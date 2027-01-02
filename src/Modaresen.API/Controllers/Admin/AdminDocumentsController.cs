using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Abstractions;
using Modaresen.Application.Features.Admin.Commands.ReviewDocument;
using Modaresen.Application.Features.Admin.Queries.GetDocumentQueue;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Entities;

namespace Modaresen.API.Controllers.Admin;

[Route("api/admin/documents")]
public class AdminDocumentsController : AdminControllerBase
{
	public record ReviewRequest(bool Approved, string? Note);

	private readonly IMediator _mediator;

	private readonly IUnitOfWork _unitOfWork;

	private readonly IDocumentStorage _storage;

	public AdminDocumentsController(IMediator mediator, IUnitOfWork unitOfWork, IDocumentStorage storage)
	{
		_mediator = mediator;
		_unitOfWork = unitOfWork;
		_storage = storage;
	}

	[HttpGet]
	public async Task<IActionResult> Queue(CancellationToken cancellationToken)
	{
		return Ok(await _mediator.Send(new GetDocumentQueueQuery(), cancellationToken));
	}

	[HttpGet("{id:guid}/file")]
	public async Task<IActionResult> File(Guid id, CancellationToken cancellationToken)
	{
		TeacherDocument? document = await _unitOfWork.TeacherDocuments.GetByIdAsync(id, cancellationToken);
		if (document == null)
		{
			return NotFound();
		}
		byte[]? bytes = await _storage.ReadAsync(document.StoredName, cancellationToken);
		if (bytes == null)
		{
			return NotFound();
		}
		return File(bytes, document.ContentType, document.OriginalName);
	}

	[HttpPost("{id:guid}/review")]
	public async Task<IActionResult> Review(Guid id, [FromBody] ReviewRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new ReviewDocumentCommand(id, request.Approved, request.Note ?? string.Empty, base.AdminEmail), cancellationToken);
		return NoContent();
	}
}
