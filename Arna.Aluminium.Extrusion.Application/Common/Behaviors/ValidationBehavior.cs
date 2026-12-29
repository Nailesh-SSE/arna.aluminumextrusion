using Arna.Aluminium.Extrusion.Share.Models;
using FluentValidation;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            if (failures.Count != 0)
            {
                var errors = failures.Select(f => f.ErrorMessage).ToList();

                // If response type is Result, return Result.Failure without throwing exception
                if (typeof(TResponse) == typeof(Result))
                {
                    return (TResponse)(object)Result.Failure(errors);
                }

                // If response type is Result<T>, return Result<T>.Failure without throwing exception
                if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
                {
                    var failureMethod = typeof(TResponse).GetMethod("Failure", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static, null, new[] { typeof(List<string>) }, null)
                                       ?? typeof(TResponse).GetMethod("Failure", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static, null, new[] { typeof(List<string>), typeof(string) }, null);

                    if (failureMethod != null)
                    {
                        var parameters = failureMethod.GetParameters().Length == 1
                            ? new object[] { errors }
                            : new object[] { errors, "Validation failed." };

                        return (TResponse)failureMethod.Invoke(null, parameters)!;
                    }
                }

                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}
