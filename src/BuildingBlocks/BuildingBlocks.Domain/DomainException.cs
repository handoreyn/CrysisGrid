namespace BuildingBlocks.Domain;

/// <summary>
/// Represents an exception that occurs within the domain layer of the application.
/// This exception is used to indicate errors that are related to business rules
/// invariants, or other domain-specific issues.  
/// </summary>
public sealed class DomainException(string message) : Exception(message);