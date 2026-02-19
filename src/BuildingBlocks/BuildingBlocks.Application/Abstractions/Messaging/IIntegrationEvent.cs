using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>
/// Represents an integration event that can be published to an event bus or message broker.
/// Integration events are used to communicate between different bounded contexts or microservices 
/// in a distributed system. They typically contain information about a specific event that has occurred,
/// such as a change in state or an action that has been performed. The IIntegrationEvent interface defines the basic
/// properties that all integration events should have, such as an identifier, timestamp, and event type. 
/// </summary>
public interface IIntegrationEvent
{
    Guid Id { get; }

    TenantId TenantId { get; }

    DateTime OccurredOnUtc { get; }

    string Type { get; }

    int Version { get; }
}