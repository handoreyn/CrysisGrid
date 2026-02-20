using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain.Primitives;

namespace Incident.Infrastructure.Persistence.Outbox;

public sealed class IncidentOutboxMessage : IOutboxMessage
{
    public Guid Id { get; private set; }

    public TenantId TenantId { get; private set; } = default!;

    public DateTime OccurredOnUtc { get; private set; }

    public string Type { get; private set; } = default!;

    public string Payload { get; private set; } = default!;

    public int Version { get; private set; }

    public int RetryCount { get; private set; }
    public DateTime? NextRetryAtUtc { get; private set; }
    public DateTime? ProcessedOnUtc { get; private set; }
    public DateTime? DeadLetterOnUtc { get; private set; }
    public string? LastError { get; private set; }

    public static IncidentOutboxMessage Create(IIntegrationEvent integrationEvent, string payload)
    {
        return new IncidentOutboxMessage
        {
            Id = integrationEvent.Id,
            TenantId = integrationEvent.TenantId,
            OccurredOnUtc = integrationEvent.OccurredOnUtc,
            Type = integrationEvent.Type,
            Version = integrationEvent.Version,
            Payload = payload
        };
    }
}