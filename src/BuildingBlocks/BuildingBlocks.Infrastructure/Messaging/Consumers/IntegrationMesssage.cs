using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Infrastructure.Messaging.Consumers;

public sealed record IntegrationMessage(
    Guid MessageId,
    TenantId TenantId,
    string Type,
    int Version,
    string Payload,
    DateTime ReceivedOnUtc);