using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.Messaging.Consumers;

public sealed class IntegrationMessageDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IntegrationHandlerRegistry _registry;

    public IntegrationMessageDispatcher(IServiceProvider serviceProvider, IntegrationHandlerRegistry registry)
    {
        _serviceProvider = serviceProvider;
        _registry = registry;
    }

    public async Task DispatchAsync(IntegrationMessage message, CancellationToken cancellationToken)
    {
        if (!_registry.TryGet(message.Type, message.Version, out var handlerType))
            throw new InvalidOperationException(
                $"No integration handler registered for {message.Type} v{message.Version}.");

        var handler = (IIntegrationMessageHandler)_serviceProvider.GetRequiredService(handlerType);
        await handler.HandleAsync(message, cancellationToken);
    }

}