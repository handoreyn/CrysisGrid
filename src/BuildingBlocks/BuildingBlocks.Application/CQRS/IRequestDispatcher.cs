namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Defines an interface for dispatching requests to their appropriate handlers. The IRequestDispatcher is responsible
/// for sending a request of type IRequest<TResponse> and returning a response of type TResponse. This interface 
/// abstracts the process of locating and invoking the correct handler for
/// a given request, allowing for a decoupled architecture where the sender of the request
///  does not need to know about the specific handler implementation. 
/// The Send method takes a request and an optional cancellation token,
/// enabling asynchronous processing and cancellation support.
/// </summary>
public interface IRequestDispatcher
{
    /// <summary>
    /// Sends a request to the appropriate handler and returns a response. The method takes a request of 
    /// type IRequest<TResponse> and an optional cancellation token. The implementation of
    /// this method should locate the correct handler for the given request, invoke it, and return the resulting 
    /// response. This allows for a clean separation of concerns, where the sender of the request does not need to 
    /// be aware of the specific handler or its implementation details.
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}