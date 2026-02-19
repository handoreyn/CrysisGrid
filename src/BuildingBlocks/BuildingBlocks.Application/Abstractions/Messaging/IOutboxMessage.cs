using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IOutboxMessage
{
    Guid Id { get; }

    TenantId TenantId { get; }

    DateTime OccurredOnUtc { get; }

    string Type { get; }

    string Payload { get; }

    int Version { get; }
}