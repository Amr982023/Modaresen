using System;
using MediatR;

namespace Modaresen.Application.Features.StudentAccounts.Commands.UpdateStudentProfile;

public record UpdateStudentProfileCommand(Guid StudentAccountId, string DisplayName) : IRequest<bool>, IBaseRequest;
