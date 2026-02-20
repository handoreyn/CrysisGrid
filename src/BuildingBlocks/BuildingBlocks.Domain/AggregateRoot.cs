namespace BuildingBlocks.Domain;

/// <summary>
/// Represents the base class for aggregate roots in the domain model.
/// An aggregate root is a special type of entity that serves as the entry point for a cluster of related entities and
/// value objects. It is responsible for maintaining the integrity of the aggregate and enforcing business.
/// </summary>
/// <typeparam name="TId"></typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>, IHasDomainEvents where TId : StronglyTypedId
{
    private readonly List<IDomainEvent> _domainEvents = [];
    /// <summary>
    /// Gets the collection of domain events that have occurred within the aggregate root.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    /// <summary>
    /// Clears all domain events from the aggregate root.
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>
    /// Adds a domain event to the aggregate root's collection of events.
    /// </summary>
    /// <param name="domainEvent"></param>
    protected void Raise(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent, nameof(domainEvent));
        _domainEvents.Add(domainEvent);
    }

}