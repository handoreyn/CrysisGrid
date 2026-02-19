namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IEventSerializer
{
    string Serialize(IIntegrationEvent integrationEvent);
}