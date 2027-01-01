using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.VerifyStudentEmail;

public record VerifyStudentEmailCommand(string Token) : IRequest<bool>, IBaseRequest;
