using FluentValidation;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Admin.Teachers;

public record CreateTeacherResult(Guid Id, string Slug);

/// <summary>Adding a teacher by hand, so the directory does not depend on self sign-up.</summary>
public record CreateTeacherCommand(
    string Name,
    string Headline,
    string Bio,
    int YearsExperience,
    bool AvailableNow,
    int HomeAreaId,
    string? Slug,
    string? PhotoUrl,
    string AdminEmail) : IRequest<CreateTeacherResult>;

public class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, CreateTeacherResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateTeacherCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<CreateTeacherResult> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
    {
        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? $"teacher-{Guid.NewGuid():N}"[..16]
            : request.Slug.Trim().ToLowerInvariant();

        if (await _unitOfWork.Teachers.AnyAsync(t => t.Slug == slug, cancellationToken))
            throw new DomainException("this slug is already used");

        var teacher = new Teacher(slug, request.Name, request.Headline ?? string.Empty, request.HomeAreaId);
        teacher.UpdateAdmin(request.Name, request.Headline ?? string.Empty, request.Bio ?? string.Empty, request.YearsExperience, request.AvailableNow, request.HomeAreaId);
        if (!string.IsNullOrWhiteSpace(request.PhotoUrl)) teacher.SetMedia(request.PhotoUrl!, string.Empty);

        await _unitOfWork.Teachers.AddAsync(teacher, cancellationToken);
        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "teacher.create", "Teacher", teacher.Id.ToString(), teacher.Name),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTeacherResult(teacher.Id, teacher.Slug);
    }
}

public class CreateTeacherCommandValidator : AbstractValidator<CreateTeacherCommand>
{
    public CreateTeacherCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Headline).MaximumLength(200);
        RuleFor(x => x.YearsExperience).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HomeAreaId).GreaterThan(0);
    }
}

public record UpdateTeacherCommand(
    Guid Id,
    string Name,
    string Headline,
    string Bio,
    int YearsExperience,
    bool AvailableNow,
    int HomeAreaId,
    string AdminEmail) : IRequest<Unit>;

public class UpdateTeacherCommandHandler : IRequestHandler<UpdateTeacherCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTeacherCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new DomainException("teacher not found");

        teacher.UpdateAdmin(request.Name, request.Headline, request.Bio, request.YearsExperience, request.AvailableNow, request.HomeAreaId);
        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "teacher.update", "Teacher", teacher.Id.ToString(), teacher.Name),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public class UpdateTeacherCommandValidator : AbstractValidator<UpdateTeacherCommand>
{
    public UpdateTeacherCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Headline).MaximumLength(200);
        RuleFor(x => x.YearsExperience).GreaterThanOrEqualTo(0);
    }
}

/// <summary>Hide or show a teacher on the public site without deleting anything.</summary>
public record SetTeacherVisibilityCommand(Guid Id, bool Active, string AdminEmail) : IRequest<Unit>;

public class SetTeacherVisibilityCommandHandler : IRequestHandler<SetTeacherVisibilityCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public SetTeacherVisibilityCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(SetTeacherVisibilityCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new DomainException("teacher not found");

        if (request.Active) teacher.Show(); else teacher.Hide();

        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, request.Active ? "teacher.show" : "teacher.hide", "Teacher", teacher.Id.ToString(), teacher.Name),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public record SetTeacherVerificationCommand(Guid Id, bool Verified, string? Detail, string AdminEmail) : IRequest<Unit>;

public class SetTeacherVerificationCommandHandler : IRequestHandler<SetTeacherVerificationCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public SetTeacherVerificationCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(SetTeacherVerificationCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new DomainException("teacher not found");

        if (request.Verified) teacher.VerifyAll(request.Detail ?? "تم التحقق من الأوراق في المركز");
        else
        {
            foreach (var kind in Enum.GetValues<VerificationKind>())
                teacher.SetVerification(kind, false);
        }

        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, request.Verified ? "teacher.verify" : "teacher.unverify", "Teacher", teacher.Id.ToString(), teacher.Name),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

/// <summary>Soft delete: the record and its reviews stay in the database, the teacher leaves the site.</summary>
public record DeleteTeacherCommand(Guid Id, string AdminEmail) : IRequest<Unit>;

public class DeleteTeacherCommandHandler : IRequestHandler<DeleteTeacherCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTeacherCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(DeleteTeacherCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new DomainException("teacher not found");

        teacher.SoftDelete();
        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "teacher.delete", "Teacher", teacher.Id.ToString(), teacher.Name),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public record RestoreTeacherCommand(Guid Id, string AdminEmail) : IRequest<Unit>;

public class RestoreTeacherCommandHandler : IRequestHandler<RestoreTeacherCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public RestoreTeacherCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(RestoreTeacherCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new DomainException("teacher not found");

        teacher.Restore();
        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "teacher.restore", "Teacher", teacher.Id.ToString(), teacher.Name),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
