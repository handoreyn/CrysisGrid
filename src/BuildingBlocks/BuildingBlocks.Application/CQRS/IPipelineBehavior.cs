namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Defines a delegate that represents the next handler in the pipeline for processing a request. This delegate is used in the context of a pipeline behavior, allowing for additional processing before or after the main request handler is invoked.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
/// <returns></returns>
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

/// <summary>
/// Defines a behavior that can be applied to a request handling pipeline. This interface allows for the implementation of cross-cutting concerns such as logging, validation, or transaction management around the processing of a request. The Handle method is called with the request, a delegate to invoke the next handler in the pipeline, and a cancellation token. Implementations of this interface can perform actions before and after invoking the next handler, enabling a flexible and modular approach to request processing.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}