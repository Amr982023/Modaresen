using MediatR;
using Microsoft.AspNetCore.Mvc;
using Modaresen.Application.Features.Teachers.Queries.GetTeacherBySlug;
using Modaresen.Application.Features.Teachers.Queries.SearchTeachers;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/teachers")]
public class TeachersController : ControllerBase
{
    private readonly IMediator _mediator;

    public TeachersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] int? subject,
        [FromQuery] int? grade,
        [FromQuery] int? area,
        [FromQuery] int? mode,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? q,
        [FromQuery] string sort = "rating",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 6,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new SearchTeachersQuery(subject, grade, area, mode, maxPrice, q, sort, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTeacherBySlugQuery(slug), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
