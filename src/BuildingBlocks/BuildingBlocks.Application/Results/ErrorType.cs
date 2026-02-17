namespace BuildingBlocks.Application.Results;

/// <summary>
/// Represents the type of an error that can occur in the application.
/// </summary>
public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5
}