using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.CQRS;

/// <inheritdoc path="IRequestDispatcher"/>
public sealed class RequestDispatcher : IRequestDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public RequestDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var requestType = request.GetType();

        // Resolve the handler: IrequestHandler<ConcreteRequest, TResponse>
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        var handler = _serviceProvider.GetRequiredService(handlerType);

        // Resolve pipeline behaviors: IPipelineBehavior<ConcreteRequest, TResponse>
        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, typeof(TResponse));
        var behaviors = _serviceProvider.GetServices(behaviorType).Cast<object>().ToArray();

        RequestHandlerDelegate<TResponse> handlerDelegate = () => (Task<TResponse>)handlerType
                .GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.Handle))!
                .Invoke(handler, [request, cancellationToken])!;

        foreach (var behavior in behaviors.Reverse())
        {
            var next = handlerDelegate;

            handlerDelegate = () => (Task<TResponse>)behaviorType
                  .GetMethod(nameof(IPipelineBehavior<IRequest<TResponse>, TResponse>.Handle))!
                  .Invoke(behavior, [request, next, cancellationToken])!;
        }

        return handlerDelegate();
    }
}