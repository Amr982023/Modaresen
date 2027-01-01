using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Modaresen.Application.Abstractions;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;

public class RegisterTeacherCommandHandler : IRequestHandler<RegisterTeacherCommand, RegisterTeacherResult>
{
	private readonly IUnitOfWork _unitOfWork;

	private readonly IPasswordHasher _passwordHasher;

	public RegisterTeacherCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
	{
		_unitOfWork = unitOfWork;
		_passwordHasher = passwordHasher;
	}

	public async Task<RegisterTeacherResult> Handle(RegisterTeacherCommand request, CancellationToken cancellationToken)
	{
		string email = request.Email.Trim().ToLowerInvariant();
		if (await _unitOfWork.TeacherAccounts.GetByEmailAsync(email, cancellationToken) != null)
		{
			throw new DomainException("هذا البريد مسجل بالفعل");
		}
		string slug = $"t-{Guid.NewGuid():N}".Substring(0, 12);
		Teacher teacher = new Teacher(slug, request.Name, request.Headline ?? string.Empty, request.HomeAreaId);
		teacher.UpdateAdmin(request.Name, request.Headline ?? string.Empty, request.Bio ?? string.Empty, 0, availableNow: true, request.HomeAreaId);
		teacher.SetPhone(request.Phone);
		teacher.SubmitForReview();
		await _unitOfWork.Teachers.AddAsync(teacher, cancellationToken);
		await _unitOfWork.TeacherAccounts.AddAsync(TeacherAccount.Create(teacher.Id, email, _passwordHasher.Hash(request.Password)), cancellationToken);
		await _unitOfWork.SaveChangesAsync(cancellationToken);
		return new RegisterTeacherResult(teacher.Id, teacher.Slug, teacher.PublicationStatus.ToString(), "تم إنشاء الحساب، والملف في انتظار مراجعة الإدارة قبل النشر.");
	}
}
