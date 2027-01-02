using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.VerifyTeacherEmail;

public record VerifyTeacherEmailCommand(string Token) : IRequest<bool>, IBaseRequest;
