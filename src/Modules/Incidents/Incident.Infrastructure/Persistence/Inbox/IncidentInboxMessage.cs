using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain.Primitives;

namespace Incident.Infrastructure.Persistence.Inbox;

public sealed class IncidentInboxMessage : IInboxMessageEnttiy
{
    public Guid MessageId { get; private set; }

    public DateTime ReceivedOnUtc { get; private set; }

    public string Type { get; private set; } = default!;

    public int Version { get; private set; }

    public TenantId TenantId { get; private set; } = default!;

    private IncidentInboxMessage()
    {
    }

    public static IncidentInboxMessage Create(
        Guid messageId,
        TenantId tenantId,
        string type,
        int version,
        DateTime receivedOnUtc)
    {
        return new IncidentInboxMessage
        {
            MessageId = messageId,
            Type = type,
            Version = version,
            ReceivedOnUtc = receivedOnUtc,
            TenantId = tenantId
        };
    }
}