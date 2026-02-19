using BuildingBlocks.Application.CQRS;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Application.Validation;

using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>, IOrderedPipelineBehavior
    where TRequest : IRequest<TResponse>
{
    public int Order => 10;

    private readonly IServiceProvider _serviceProvider;

    public ValidationBehavior(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validators = _serviceProvider.GetServices<IValidator<TRequest>>()?.ToArray();
        if (validators is null || validators.Length == 0) return await next();

        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            if (!result.IsValid) failures.AddRange(result.Errors);
        }

        if (failures.Count == 0) return await next();

        var description = string.Join(" | ", failures.Select(e => $"{e.Property}: {e.Message}"));

        return CreateFailureResponse(new Error(
            "Validation.Error",
            description,
            ErrorType.Validation));
    }

    private static TResponse CreateFailureResponse(Error error)
    {
        if (typeof(TResponse) == typeof(Result)) return (TResponse)(object)Result.Failure(error);

        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var failureMethod = typeof(TResponse).GetMethod("Failure", [typeof(Error)]);

            return failureMethod is null
                ? throw new InvalidOperationException("Result<>.Failire(Error) not found.")
                : (TResponse)failureMethod.Invoke(null, [error])!;
        }

        throw new InvalidOperationException(
            $"ValidationBehavior can only map to Result/Result<T>. Found {typeof(TResponse).Name}");
    }
}