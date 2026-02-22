namespace BuildingBlocks.Infrastructure.Messaging.Consumers;

public interface IIntegrationMessageHandler
{
    Task HandleAsync(IntegrationMessage message, CancellationToken cancellationToken);
}