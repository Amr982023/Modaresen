using MediatR;
using Microsoft.Extensions.Logging;

namespace Modaresen.Application.Common.Behaviours;

/// <summary>Cross-cutting logging, also in a behaviour rather than repeated per handler.</summary>
public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling {Request}", typeof(TRequest).Name);
        try
        {
            return await next();
        }
        finally
        {
            _logger.LogInformation("Handled {Request}", typeof(TRequest).Name);
        }
    }
}
