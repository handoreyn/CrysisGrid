namespace BuildingBlocks.Application.CQRS;

/// <summary>
/// Represents a command in the CQRS pattern, which is an instruction to perform an action that may change the state
/// of the application. It contains a response type that indicates the expected result of handling the command.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface ICommand<out TResponse>;

/// <summary>
/// Defines a handler for a specific command type, responsible for processing the command and returning a response.
/// The handler takes a command of type TCommand and returns a response of type TResponse.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface ICommandHandler<TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    /// <summary>
    /// Handles the given command and returns a response. The implementation of this method should contain the logic
    /// to process the command and produce the appropriate result based on the command's intent.
    /// The CancellationToken can be used to cancel the operation if needed.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> Handle(TCommand command, CancellationToken cancellationToken);
}