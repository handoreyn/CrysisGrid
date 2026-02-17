namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Represents a request in the CQRS pattern, which can be either a command or a query. It contains a 
/// response type that indicates the expected result of handling the request.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface IRequest<out TResponse>;