using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Modaresen.API.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
public abstract class AdminControllerBase : ControllerBase
{
	protected string AdminEmail => base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name") ?? "unknown";
}
