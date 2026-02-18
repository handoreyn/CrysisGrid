namespace BuildingBlocks.Application.Results;

/// <summary>
/// Represents an exception that occurs during validation of input data or business rules.
/// </summary>
/// <param name="message"></param>
public sealed class ValidationException(string message) : Exception(message);