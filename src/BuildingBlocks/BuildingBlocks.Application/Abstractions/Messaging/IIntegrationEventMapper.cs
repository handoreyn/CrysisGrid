using BuildingBlocks.Domain;

namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>
/// Defines a mapper that converts a domain event into one or more integration events.
/// </summary>
/// <typeparam name="TDomainEvent">
/// The domain event type this mapper can handle.
/// </typeparam>
public interface IIntegrationEventMapper<in TDomainEvent> where TDomainEvent : IDomainEvent
{
    /// <summary>
    /// Creates integration events from the provided domain event instance.
    /// </summary>
    /// <param name="domainEvent">The domain event to transform.</param>
    /// <returns>
    /// A sequence of integration events derived from <paramref name="domainEvent" />.
    /// </returns>
    IEnumerable<IIntegrationEvent> Map(TDomainEvent domainEvent);
}
