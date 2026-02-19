using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Primitives;

namespace Incident.Domain.Incidents;

public sealed record IncidentCreatedDomainEvent(
    TenantId TenantId,
    Guid IncidentId,
    string Title
) : IDomainEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}