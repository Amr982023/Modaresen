using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RemoveMyTeacherPrice;

public record RemoveMyTeacherPriceCommand(
	Guid AccountId,
	int SubjectId,
	int GradeId,
	int AreaId,
	int Mode) : IRequest<Unit>, IBaseRequest;
