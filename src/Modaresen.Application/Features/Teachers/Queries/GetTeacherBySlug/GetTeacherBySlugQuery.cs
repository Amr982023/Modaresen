using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;

public record GetTeacherBySlugQuery(string Slug) : IRequest<TeacherProfileDto?>, IBaseRequest;
