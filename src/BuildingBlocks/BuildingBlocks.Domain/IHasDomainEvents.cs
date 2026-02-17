namespace BuildingBlocks.Domain;

/// <summary>
/// Interface for entities that have domain events.
/// This allows us to track and manage domain events associated with an entity,
/// enabling a more decoupled and event-driven architecture.
/// </summary>
public interface IHasDomainEvents
{
    /// <summary>
    /// Gets the collection of domain events associated with the entity.
    /// </summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    /// <summary>
    /// Clears the collection of domain events.
    /// This is typically called after the events have been dispatched
    /// to ensure that they are not processed multiple times.
    /// </summary>
    void ClearDomainEvents();
}