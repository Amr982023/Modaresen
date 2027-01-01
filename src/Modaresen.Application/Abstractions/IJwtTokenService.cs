using System;
using System.Collections.Generic;

namespace Modaresen.Application.Abstractions;

public interface IJwtTokenService
{
	JwtToken CreateAccessToken(Guid userId, string displayName, IEnumerable<string> permissions);
}
