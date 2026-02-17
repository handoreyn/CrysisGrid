namespace BuildingBlocks.Application.CQRS;
/// <summary>
/// Defines a handler for a specific command type, responsible for processing the command and returning a response.
/// The handler takes a command of type TCommand and returns a response of type TResponse.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>;