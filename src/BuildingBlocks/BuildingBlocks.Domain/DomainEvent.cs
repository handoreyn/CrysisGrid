namespace BuildingBlocks.Domain;

/// <inheritdoc />
public abstract class DomainEvent : IDomainEvent
{
    public Guid Id => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
}