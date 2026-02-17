using BuildingBlocks.Application.CQRS;

namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Represents a handler for a request in the CQRS pattern, which is responsible for processing the 
/// request and returning a response.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Handles the given request and returns a response. The implementation of this method
    /// should contain the logic to process the request and produce the
    /// appropriate response based on the type of request.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}