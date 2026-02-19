using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Application.Abstractions.Messaging;

public abstract record IntegrationEvent(TenantId TenantId, int Version) : IIntegrationEvent
{
    public Guid Id => Guid.NewGuid();

    public DateTime OccurredOnUtc => DateTime.UtcNow;

    public string Type => GetType().Name;
}