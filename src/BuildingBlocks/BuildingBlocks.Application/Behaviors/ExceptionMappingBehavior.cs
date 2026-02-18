using System.Reflection;

using BuildingBlocks.Application.CQRS;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Domain;

namespace BuildingBlocks.Application.Behaviors;

public sealed class ExceptionMappingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>,
    IOrderedPipelineBehavior
    where TRequest : IRequest<TResponse>
{
    public int Order => 0;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (DomainException ex)
        {
            return CreateFailureResponse(CommonErrors.DomainViolation(ex.Message));
        }
        catch (ValidationException ex)
        {
            return CreateFailureResponse(CommonErrors.Validation(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return CreateFailureResponse(CommonErrors.Unauthorized(ex.Message));
        }
        catch (Exception)
        {
            // Log the exception here if needed
            return CreateFailureResponse(CommonErrors.Failure("An unexpected error occurred."));
        }
    }

    private static TResponse CreateFailureResponse(Error error)
    {
        if (typeof(TResponse) == typeof(Result)) return (TResponse)(object)Result.Failure(error);

        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var failureMethod = typeof(TResponse).GetMethod("Failure",
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: [typeof(Error)],
                modifiers: null) ?? throw new InvalidOperationException(
                    $"Result<>.Failure(Error) method not found for {typeof(TResponse).Name}");

            return (TResponse)failureMethod.Invoke(null, [error])!;
        }

        throw new InvalidOperationException(
            $"ExceptionMappingBehavior can only map to Result or Result<>. Current response: {typeof(TResponse).FullName}");

    }
}