using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain.Primitives;

namespace Incident.Infrastructure.Persistence.Outbox;

public sealed class IncidentOutboxMessage : IOutboxMessageEntity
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
    public DateTime? DeadLetteredOnUtc { get; private set; }
    public string? LastError { get; private set; }

    public DateTime? ProccessedOnUtc { get; private set; }

    public DateTime? LockedUntilUtc { get; private set; }

    public string? LockedBy { get; private set; }

    public static IncidentOutboxMessage Create(IIntegrationEvent integrationEvent, string payload)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        ArgumentNullException.ThrowIfNull(payload);

        return new IncidentOutboxMessage
        {
            Id = integrationEvent.Id,
            TenantId = integrationEvent.TenantId,
            OccurredOnUtc = integrationEvent.OccurredOnUtc,
            Type = integrationEvent.Type,
            Version = integrationEvent.Version,
            Payload = payload,

            RetryCount = 0,
            NextRetryAtUtc = null,
            ProcessedOnUtc = null,
            DeadLetteredOnUtc = null,
            LastError = null,
            LockedUntilUtc = null,
            LockedBy = null
        };
    }

    public void MarkFailed(DateTime utcNow, int maxRetry, string error)
    {
        RetryCount++;
        LastError = error;

        if (RetryCount >= maxRetry)
        {
            DeadLetteredOnUtc = utcNow;
            NextRetryAtUtc = null;
            return;
        }

        var delaySeconds = Math.Min(300, (int)Math.Pow(2, RetryCount));
        NextRetryAtUtc = utcNow.AddSeconds(delaySeconds);
    }

    public void MarkProcessed(DateTime utcNow)
    {
        ProccessedOnUtc = utcNow;
        LastError = null;
        NextRetryAtUtc = null;
    }

    public void ReleaseLock()
    {
        LockedUntilUtc = null;
        LockedBy = null;
    }
}