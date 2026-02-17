namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Defines a handler for a specific query type, responsible for processing the query and returning a response.
/// The handler takes a query of type TQuery and returns a response of type TResponse.
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;