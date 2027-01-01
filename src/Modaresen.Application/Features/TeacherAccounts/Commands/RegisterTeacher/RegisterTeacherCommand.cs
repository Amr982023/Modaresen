using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;

public record RegisterTeacherCommand(string Name, string Email, string Password, string Phone, string Headline, int HomeAreaId, string? Bio) : IRequest<RegisterTeacherResult>, IBaseRequest;
