using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modaresen.Application.Common.Models;

namespace Modaresen.Application.Abstractions;

/// <summary>Read models for the teacher area. Every call is scoped to the signed-in teacher.</summary>
public interface ITeacherQueries
{
	Task<IReadOnlyList<MyTeacherRequestRowDto>> GetMyRequestsAsync(Guid teacherId, CancellationToken cancellationToken = default(CancellationToken));
}
