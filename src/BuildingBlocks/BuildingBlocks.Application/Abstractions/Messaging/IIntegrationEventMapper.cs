using BuildingBlocks.Domain;

namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IIntegrationEventMapper
{
    IEnumerable<IIntegrationEvent> Map(IDomainEvent domainEvent);
}