using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.Admin.Commands.CreateTeacher;

public class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, CreateTeacherResult>
{
	private readonly IUnitOfWork _unitOfWork;

	public CreateTeacherCommandHandler(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<CreateTeacherResult> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
	{
		string slug = (string.IsNullOrWhiteSpace(request.Slug) ? $"teacher-{Guid.NewGuid():N}".Substring(0, 16) : request.Slug.Trim().ToLowerInvariant());
		if (await _unitOfWork.Teachers.AnyAsync((Teacher t) => t.Slug == slug, cancellationToken))
		{
			throw new DomainException("this slug is already used");
		}
		Teacher teacher = new Teacher(slug, request.Name, request.Headline ?? string.Empty, request.HomeAreaId);
		teacher.UpdateAdmin(request.Name, request.Headline ?? string.Empty, request.Bio ?? string.Empty, request.YearsExperience, request.AvailableNow, request.HomeAreaId);
		if (!string.IsNullOrWhiteSpace(request.PhotoUrl))
		{
			teacher.SetMedia(request.PhotoUrl, string.Empty);
		}
		await _unitOfWork.Teachers.AddAsync(teacher, cancellationToken);
		await _unitOfWork.Audit.AddAsync(AdminAuditEntry.Create(request.AdminEmail, "teacher.create", "Teacher", teacher.Id.ToString(), teacher.Name), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return new CreateTeacherResult(teacher.Id, teacher.Slug);
	}
}
