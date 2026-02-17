using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Domain;

/// <summary>
/// Represents the base class for entities in the domain model.
/// An entity is an object that has a distinct identity that runs through time and different states.
/// </summary>
/// <typeparam name="TId"></typeparam>
public abstract class Entity<TId> where TId : StronglyTypedId
{
    public TId Id { get; protected set; } = default!;
    public TenantId TenantId { get; protected set; } = default!;

    public override bool Equals(object? obj)
    {
        if (obj is not Entity<TId> other) return false;

        if (ReferenceEquals(this, other)) return true;

        if (Id is null || other.Id is null) return false;

        return Id.Equals(other.Id);
    }

    public override int GetHashCode() => Id!.GetHashCode();
}