using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Common.Models;
using Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;
using Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/teachers")]
public class TeachersController : ControllerBase
{
	private readonly IMediator _mediator;

	public TeachersController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpGet]
	public async Task<IActionResult> Search([FromQuery] int? subject, [FromQuery] int? grade, [FromQuery] int? area, [FromQuery] int? mode, [FromQuery] decimal? maxPrice, [FromQuery] string? q, [FromQuery] string sort = "rating", [FromQuery] int page = 1, [FromQuery] int pageSize = 6, CancellationToken cancellationToken = default(CancellationToken))
	{
		return Ok(await ((ISender)_mediator).Send<PagedResult<TeacherCardDto>>((IRequest<PagedResult<TeacherCardDto>>)(object)new SearchTeachersQuery(subject, grade, area, mode, maxPrice, q, sort, page, pageSize), cancellationToken));
	}

	[HttpGet("{slug}")]
	public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
	{
		TeacherProfileDto teacherProfileDto = await ((ISender)_mediator).Send<TeacherProfileDto>((IRequest<TeacherProfileDto>)(object)new GetTeacherBySlugQuery(slug), cancellationToken);
		IActionResult result;
		if ((object)teacherProfileDto != null)
		{
			IActionResult actionResult = Ok(teacherProfileDto);
			result = actionResult;
		}
		else
		{
			IActionResult actionResult = NotFound();
			result = actionResult;
		}
		return result;
	}
}
