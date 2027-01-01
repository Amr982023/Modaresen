using System;
using MediatR;

namespace Modaresen.Application.Features.TeacherAccounts.Commands.UpdateTeacherSettings;

public record UpdateTeacherSettingsCommand(Guid AccountId, string Phone, string PhoneVisibility) : IRequest<Unit>, IBaseRequest;
