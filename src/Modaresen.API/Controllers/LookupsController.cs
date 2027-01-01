using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Abstractions;

namespace Modaresen.API.Controllers;

/// <summary>The subjects, grades and areas a profile or a price point can use, straight from the database.</summary>
[ApiController]
[Route("api/lookups")]
public class LookupsController : ControllerBase
{
	private readonly IAdminQueries _queries;

	public LookupsController(IAdminQueries queries)
	{
		_queries = queries;
	}

	[HttpGet]
	[AllowAnonymous]
	public async Task<IActionResult> Get(CancellationToken cancellationToken)
	{
		var lookups = await _queries.GetLookupsAsync(cancellationToken);
		return Ok(new
		{
			subjects = lookups.Subjects,
			grades = lookups.Grades,
			areas = lookups.Areas
		});
	}
}
