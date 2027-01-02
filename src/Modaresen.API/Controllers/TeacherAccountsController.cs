using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Modaresen.Application.Features.TeacherAccounts.Commands.ChangeTeacherPassword;
using Modaresen.Application.Features.TeacherAccounts.Commands.ForgotTeacherPassword;
using Modaresen.Application.Features.TeacherAccounts.Commands.RegisterTeacher;
using Modaresen.Application.Features.TeacherAccounts.Commands.ResendTeacherVerification;
using Modaresen.Application.Features.TeacherAccounts.Commands.ResetTeacherPassword;
using Modaresen.Application.Features.TeacherAccounts.Commands.VerifyTeacherEmail;
using Modaresen.Application.Features.TeacherAccounts.Commands.TeacherLogin;
using Modaresen.Application.Features.TeacherAccounts.Commands.RemoveMyTeacherPrice;
using Modaresen.Application.Features.TeacherAccounts.Commands.SetMyTeacherPrice;
using Modaresen.Application.Features.TeacherAccounts.Commands.UpdateMyTeacherProfile;
using Modaresen.Application.Features.TeacherAccounts.Commands.UpdateTeacherSettings;
using Modaresen.Application.Features.TeacherAccounts.Commands.UploadTeacherDocument;
using Modaresen.Application.Features.TeacherAccounts.Queries.GetMyDocuments;
using Modaresen.Application.Features.TeacherAccounts.Queries.GetMyTeacherProfile;
using Modaresen.Application.Features.TeacherAccounts.Queries.GetMyTeacherRequests;

namespace Modaresen.API.Controllers;

[ApiController]
[Route("api/teacher-accounts")]
public class TeacherAccountsController : ControllerBase
{
	public record RegisterRequest(string Name, string Email, string Password, string Phone, string? Headline, int HomeAreaId, string? Bio);

	public record LoginRequest(string Email, string Password);

	public record UpdateTeacherSettingsRequest(string Phone, string PhoneVisibility);

	public record UpdateProfileRequest(string Headline, string? Bio, int YearsExperience, bool AvailableNow, int HomeAreaId, string? PhotoUrl);

	public record SetPriceRequest(int SubjectId, int GradeId, int AreaId, int Mode, decimal PricePerHour);

	public record ForgotPasswordRequest(string Email);

	public record ResetPasswordRequest(string Token, string Password);

	public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

	public record VerifyEmailRequest(string Token);

	private readonly IMediator _mediator;

	public TeacherAccountsController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost("register")]
	[AllowAnonymous]
	[EnableRateLimiting("public-write")]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<RegisterTeacherResult>((IRequest<RegisterTeacherResult>)(object)new RegisterTeacherCommand(request.Name, request.Email, request.Password, request.Phone, request.Headline ?? string.Empty, request.HomeAreaId, request.Bio), cancellationToken));
	}

	[HttpPost("login")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
	{
		return Ok(await ((ISender)_mediator).Send<TeacherLoginResult>((IRequest<TeacherLoginResult>)(object)new TeacherLoginCommand(request.Email, request.Password), cancellationToken));
	}

	private Guid? CurrentAccountId()
	{
		if (Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var parsed))
		{
			return parsed;
		}
		return null;
	}

	/// <summary>The signed-in teacher's own profile: status, rejection reason, prices and videos.</summary>
	[HttpGet("me")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> Me(CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		return Ok(await _mediator.Send(new GetMyTeacherProfileQuery(accountId.Value), cancellationToken));
	}

	/// <summary>The requests sent to this teacher, newest first.</summary>
	[HttpGet("requests")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> MyRequests(CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		return Ok(await _mediator.Send(new GetMyTeacherRequestsQuery(accountId.Value), cancellationToken));
	}

	/// <summary>What a teacher may change about their own profile. Publication stays with the admin review.</summary>
	[HttpPut("profile")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		await _mediator.Send(new UpdateMyTeacherProfileCommand(accountId.Value, request.Headline ?? string.Empty, request.Bio ?? string.Empty, request.YearsExperience, request.AvailableNow, request.HomeAreaId, request.PhotoUrl), cancellationToken);
		return NoContent();
	}

	/// <summary>Creates or updates one price point: subject, grade, area, mode and the hourly price.</summary>
	[HttpPost("prices")]
	[Authorize(Roles = "Teacher")]
	[EnableRateLimiting("public-write")]
	public async Task<IActionResult> SetPrice([FromBody] SetPriceRequest request, CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		await _mediator.Send(new SetMyTeacherPriceCommand(accountId.Value, request.SubjectId, request.GradeId, request.AreaId, request.Mode, request.PricePerHour), cancellationToken);
		return NoContent();
	}

	[HttpDelete("prices")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> RemovePrice([FromQuery] int subjectId, [FromQuery] int gradeId, [FromQuery] int areaId, [FromQuery] int mode, CancellationToken cancellationToken)
	{
		Guid? accountId = CurrentAccountId();
		if (!accountId.HasValue)
		{
			return Unauthorized();
		}
		await _mediator.Send(new RemoveMyTeacherPriceCommand(accountId.Value, subjectId, gradeId, areaId, mode), cancellationToken);
		return NoContent();
	}

	[HttpPut("settings")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> UpdateSettings([FromBody] UpdateTeacherSettingsRequest request, CancellationToken cancellationToken)
	{
		string input = base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		if (!Guid.TryParse(input, out var result))
		{
			return Unauthorized();
		}
		await ((ISender)_mediator).Send<Unit>((IRequest<Unit>)new UpdateTeacherSettingsCommand(result, request.Phone, request.PhoneVisibility), cancellationToken);
		return NoContent();
	}

	[HttpPost("forgot-password")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new ForgotTeacherPasswordCommand(request.Email), cancellationToken);
		return Ok(new
		{
			sent = true
		});
	}

	[HttpPost("reset-password")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new ResetTeacherPasswordCommand(request.Token, request.Password), cancellationToken);
		return Ok(new
		{
			reset = true
		});
	}

	[HttpPost("change-password")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await _mediator.Send(new ChangeTeacherPasswordCommand(result, request.CurrentPassword, request.NewPassword), cancellationToken);
		return NoContent();
	}

	[HttpPost("verify-email")]
	[AllowAnonymous]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request, CancellationToken cancellationToken)
	{
		await _mediator.Send(new VerifyTeacherEmailCommand(request.Token), cancellationToken);
		return Ok(new
		{
			verified = true
		});
	}

	[HttpPost("resend-verification")]
	[Authorize(Roles = "Teacher")]
	[EnableRateLimiting("login")]
	public async Task<IActionResult> ResendVerification(CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		await _mediator.Send(new ResendTeacherVerificationCommand(result), cancellationToken);
		return Ok(new
		{
			sent = true
		});
	}

	[HttpGet("documents")]
	[Authorize(Roles = "Teacher")]
	public async Task<IActionResult> MyDocuments(CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		return Ok(await _mediator.Send(new GetMyDocumentsQuery(result), cancellationToken));
	}

	[HttpPost("documents")]
	[Authorize(Roles = "Teacher")]
	[RequestSizeLimit(6_000_000)]
	public async Task<IActionResult> UploadDocument([FromForm] IFormFile? file, [FromForm] int kind, CancellationToken cancellationToken)
	{
		if (!Guid.TryParse(base.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"), out var result))
		{
			return Unauthorized();
		}
		if (file == null || file.Length == 0)
		{
			return BadRequest(new
			{
				messages = new[] { "اختار ملف الأول" }
			});
		}
		if (!Enum.IsDefined(typeof(Modaresen.Domain.Enums.VerificationKind), kind))
		{
			return BadRequest(new
			{
				messages = new[] { "نوع المستند مش معروف" }
			});
		}
		await using Stream stream = file.OpenReadStream();
		Guid id = await _mediator.Send(new UploadTeacherDocumentCommand(result, (Modaresen.Domain.Enums.VerificationKind)kind, file.FileName, file.ContentType, file.Length, stream), cancellationToken);
		return Ok(new
		{
			id
		});
	}
}
