using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.SetMyTeacherPrice;

public record SetMyTeacherPriceCommand(
	Guid AccountId,
	int SubjectId,
	int GradeId,
	int AreaId,
	int Mode,
	decimal PricePerHour) : IRequest<Unit>, IBaseRequest;
