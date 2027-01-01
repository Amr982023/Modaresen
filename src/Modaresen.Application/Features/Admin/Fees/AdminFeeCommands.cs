using FluentValidation;
using MediatR;
using Modaresen.Domain.Abstractions;
using Modaresen.Domain.Common;
using Modaresen.Domain.Entities;
using Modaresen.Domain.Enums;

namespace Modaresen.Application.Features.Admin.Fees;

public record ApplyFeeResult(int Created, int Skipped, string Period);

/// <summary>
/// The fee is applied to every teacher at once: one charge row per teacher per period,
/// so paid, unpaid and overdue are counted rather than assumed.
/// </summary>
public record ApplyFeeCommand(string Period, decimal Amount, DateTimeOffset? DueAt, string AdminEmail)
    : IRequest<ApplyFeeResult>;

public class ApplyFeeCommandHandler : IRequestHandler<ApplyFeeCommand, ApplyFeeResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public ApplyFeeCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApplyFeeResult> Handle(ApplyFeeCommand request, CancellationToken cancellationToken)
    {
        var period = request.Period.Trim();
        var teachers = await _unitOfWork.Teachers.GetBillableAsync(cancellationToken);

        var created = 0;
        var skipped = 0;
        foreach (var teacher in teachers)
        {
            var existing = await _unitOfWork.Fees.GetForTeacherAsync(teacher.Id, period, cancellationToken);
            if (existing is not null)
            {
                skipped++;
                continue;
            }

            await _unitOfWork.Fees.AddAsync(
                FeeCharge.Create(teacher.Id, period, request.Amount, request.DueAt),
                cancellationToken);
            created++;
        }

        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, "fees.apply", "FeeCharge", period,
                $"amount={request.Amount}; created={created}; skipped={skipped}"),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ApplyFeeResult(created, skipped, period);
    }
}

public class ApplyFeeCommandValidator : AbstractValidator<ApplyFeeCommand>
{
    public ApplyFeeCommandValidator()
    {
        RuleFor(x => x.Period).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Amount).GreaterThan(0).LessThan(100000);
    }
}

/// <summary>Move one teacher's charge between paid, unpaid and waived.</summary>
public record MarkFeeStatusCommand(Guid FeeId, string Status, string AdminEmail) : IRequest<Unit>;

public class MarkFeeStatusCommandHandler : IRequestHandler<MarkFeeStatusCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkFeeStatusCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(MarkFeeStatusCommand request, CancellationToken cancellationToken)
    {
        var charge = await _unitOfWork.Fees.GetByIdAsync(request.FeeId, cancellationToken)
            ?? throw new DomainException("fee not found");

        switch (request.Status.Trim().ToLowerInvariant())
        {
            case "paid": charge.MarkPaid(); break;
            case "unpaid": charge.MarkUnpaid(); break;
            case "waived": charge.Waive(); break;
            default: throw new DomainException("status must be paid, unpaid or waived");
        }

        await _unitOfWork.Audit.AddAsync(
            AdminAuditEntry.Create(request.AdminEmail, $"fee.{request.Status.ToLowerInvariant()}", "FeeCharge",
                charge.Id.ToString(), $"{charge.PeriodLabel} {charge.Amount}"),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public class MarkFeeStatusCommandValidator : AbstractValidator<MarkFeeStatusCommand>
{
    public MarkFeeStatusCommandValidator()
    {
        RuleFor(x => x.FeeId).NotEmpty();
        RuleFor(x => x.Status).NotEmpty();
    }
}
