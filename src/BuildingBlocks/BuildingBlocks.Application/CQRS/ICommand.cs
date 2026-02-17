namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Represents a command in the CQRS pattern, which is a request to perform an action that changes the state
/// of the application. It contains a response type that indicates the expected result of handling the command.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface ICommand<out TResponse> : IRequest<TResponse>;