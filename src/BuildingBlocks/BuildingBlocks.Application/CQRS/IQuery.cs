namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Represents a query in the CQRS pattern, which is a request for data that does not change the state of the
/// application. It contains a response type that indicates the expected result of handling the query.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface IQuery<out TResponse>;

/// <summary>
/// Defines a handler for a specific query type, responsible for processing the query and returning a response.
/// The handler takes a query of type TQuery and returns a response of type TResponse.
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface IQueryHandler<TQuery, TResponse> where TQuery : IQuery<TResponse>
{
    /// <summary>
    /// Handles the given query and returns a response. The implementation of this method should contain the logic
    /// to process the query and produce the appropriate result based on the query's intent.
    /// The CancellationToken can be used to cancel the operation if needed.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> Handle(TQuery query, CancellationToken cancellationToken);
}