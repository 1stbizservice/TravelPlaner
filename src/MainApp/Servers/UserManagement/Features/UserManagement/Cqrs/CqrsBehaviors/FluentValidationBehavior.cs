using System.Collections.Immutable;
using FluentValidation;
using MediatR;

namespace Tp.UserManagement.Cqrs.Behaviors;

public class FluentValidateRequestBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest : class
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(
                validators.Select(v=> v.ValidateAsync(context, cancellationToken))
            );
            var failures = results.SelectMany(r => r.Errors).Where(e=>e is not null).ToImmutableList();
            if (failures.Count > 0 ) throw new ValidationException("",failures);

        }
        return await next(cancellationToken);
    }
}