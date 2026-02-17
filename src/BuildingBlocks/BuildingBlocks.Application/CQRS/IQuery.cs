namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Represents a query in the CQRS pattern, which is a request to retrieve data without changing the state
/// of the application. It contains a response type that indicates the expected result of handling the query.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface IQuery<out TResponse> : IRequest<TResponse>;