using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminTeachers;

public record GetAdminTeachersQuery(AdminTeacherFilter Filter) : IRequest<PagedResult<AdminTeacherRowDto>>, IBaseRequest;
