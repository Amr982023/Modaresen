using MediatR;
using Modaresen.Application.Common.Models;
using Modaresen.Domain.Abstractions;

namespace Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;

public class GetTeacherBySlugQueryHandler : IRequestHandler<GetTeacherBySlugQuery, TeacherProfileDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTeacherBySlugQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TeacherProfileDto?> Handle(GetTeacherBySlugQuery request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Teachers.GetBySlugAsync(request.Slug, cancellationToken);
        if (teacher is null) return null;

        var reviews = await _unitOfWork.Reviews.GetForTeacherAsync(teacher.Id, cancellationToken);

        return new TeacherProfileDto(
            teacher.Slug,
            teacher.Name,
            teacher.Headline,
            teacher.PhotoUrl,
            teacher.CoverUrl,
            teacher.IsVerified,
            teacher.RatingAverage,
            teacher.ReviewCount,
            teacher.ConfirmedSessions,
            teacher.IsAvailableNow,
            teacher.HomeArea?.Name ?? string.Empty,
            teacher.Areas.Select(a => a.Area?.Name ?? string.Empty).ToList(),
            teacher.Prices.Select(p => p.Mode.ToString()).Distinct().ToList(),
            teacher.Bio.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList(),
            teacher.Prices.Select(p => new PriceDto(
                p.SubjectId, p.Subject?.Name ?? string.Empty,
                p.GradeId, p.Grade?.Name ?? string.Empty,
                p.AreaId, p.Area?.Name ?? string.Empty,
                p.Mode.ToString(), p.PricePerHour)).ToList(),
            teacher.Verifications.Select(v => new VerificationDto(
                v.Kind.ToString(), v.Kind.ToString(), v.Detail, v.IsVerified)).ToList(),
            reviews.Select(r => new ReviewDto("طالب", string.Empty, string.Empty, r.Score, r.Text, r.CreatedAt)).ToList());
    }
}
