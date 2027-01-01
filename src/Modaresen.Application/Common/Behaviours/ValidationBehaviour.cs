using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Modaresen.Application.Common.Behaviours;

public class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
	private readonly IEnumerable<IValidator<TRequest>> _validators;

	public ValidationBehaviour(IEnumerable<IValidator<TRequest>> validators)
	{
		_validators = validators;
	}

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		if (!_validators.Any())
		{
			return await next();
		}
		ValidationContext<TRequest> context = new ValidationContext<TRequest>(request);
		List<ValidationFailure> list = (from f in (await Task.WhenAll(_validators.Select((IValidator<TRequest> v) => ((IValidator)v).ValidateAsync((IValidationContext)(object)context, cancellationToken)))).SelectMany((ValidationResult r) => r.Errors)
			where f != null
			select f).ToList();
		if (list.Count != 0)
		{
			throw new ValidationException((IEnumerable<ValidationFailure>)list);
		}
		return await next();
	}
}
