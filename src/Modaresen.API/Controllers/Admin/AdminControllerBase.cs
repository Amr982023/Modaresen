using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Modaresen.API.Controllers.Admin;

/// <summary>
/// Every dashboard endpoint inherits this: authorisation is enforced by the API on the route,
/// not by hiding a page in the frontend.
/// </summary>
[ApiController]
[Authorize(Roles = "Admin")]
public abstract class AdminControllerBase : ControllerBase
{
    protected string AdminEmail => User.FindFirstValue(ClaimTypes.Name) ?? "unknown";
}
