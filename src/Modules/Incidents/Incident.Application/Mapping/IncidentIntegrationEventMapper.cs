using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain;

using Incident.Application.IntegrationEvents;
using Incident.Domain.Incidents;

namespace Incident.Application.Mapping;

/// <summary>
/// Maps <see cref="IncidentCreatedDomainEvent" /> instances to integration events for external consumers.
/// </summary>
public sealed class IncidentIntegrationMapper : IIntegrationEventMapper<IncidentCreatedDomainEvent>
{
    /// <summary>
    /// Converts an incident-created domain event into the corresponding integration event payload.
    /// </summary>
    /// <param name="domainEvent">The source domain event.</param>
    /// <returns>A sequence containing the mapped integration event.</returns>
    public IEnumerable<IIntegrationEvent> Map(IncidentCreatedDomainEvent domainEvent)
    {
        yield return new IncidentCreatedIntegrationEventV1(domainEvent.TenantId, domainEvent.IncidentId, domainEvent.Title);
    }
}
