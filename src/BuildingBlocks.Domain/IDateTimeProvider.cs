namespace BuildingBlocks.Domain;

/// <summary>
/// Interface for providing the current date and time. This abstraction allows us to decouple
/// our domain logic from the system clock, making it easier to test time-dependent code and
/// to control the flow of time in our application. By implementing this interface, we can
/// provide different implementations for production and testing environments, such as a fixed
/// </summary>
public interface IDateTimeProvider
{
    /// <summary>
    /// Gets the current date and time in Coordinated Universal Time (UTC).
    /// </summary>
    DateTime UtcNow { get; }
}