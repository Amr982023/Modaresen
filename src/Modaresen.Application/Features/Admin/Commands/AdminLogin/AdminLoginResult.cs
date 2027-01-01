using System;

namespace Modaresen.Application.Features.Admin.Commands.AdminLogin;

public record AdminLoginResult(string Token, DateTimeOffset ExpiresAt, string DisplayName, string Email);
