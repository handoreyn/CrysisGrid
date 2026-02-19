using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain;

using Incident.Application.IntegrationEvents;
using Incident.Domain.Incidents;

namespace Incident.Application.Mapping;

public sealed class IncidentIntegrationMapper : IIntegrationEventMapper
{
    public IEnumerable<IIntegrationEvent> Map(IDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            IncidentCreatedDomainEvent e =>
            [
                new IncidentCreatedIntegrationEventV1(e.TenantId, e.IncidentId, e.Title)
            ],
            _ => []
        };
    }
}