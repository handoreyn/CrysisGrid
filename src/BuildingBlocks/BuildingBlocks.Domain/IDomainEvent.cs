namespace BuildingBlocks.Domain;

/// <summary>
/// Represents a domain event that has occurred within the system. 
/// A domain event is a significant occurrence that is relevant to the business domain and can trigger side effects or
/// actions in response to the event. It typically contains information about the event, such as its type, 
/// timestamp, and any relevant data associated with the event.    
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier of the domain event. This identifier can be used to track and
    /// correlate events across different parts of the system.
    /// </summary>
    Guid Id { get; }
    /// <summary>
    /// Gets the date and time (in UTC) when the domain event occurred. This timestamp can be used to determine
    /// the order of events and to track the history of events within the system.
    /// </summary>
    DateTime OccurredOnUtc { get; }
}