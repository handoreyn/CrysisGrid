using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IInboxMessageEnttiy
{
    TenantId TenantId { get; }
    Guid MessageId { get; }
    DateTime ReceivedOnUtc { get; }
    string Type { get; }
    int Version { get; }
}