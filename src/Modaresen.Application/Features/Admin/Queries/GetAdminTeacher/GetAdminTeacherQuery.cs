using System;
using MediatR;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Features.Admin.Queries.GetAdminTeacher;

public record GetAdminTeacherQuery(Guid Id) : IRequest<AdminTeacherDetailDto?>, IBaseRequest;
