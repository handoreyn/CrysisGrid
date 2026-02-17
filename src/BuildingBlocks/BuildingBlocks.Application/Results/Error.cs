namespace BuildingBlocks.Application.Results;

/// <summary>
/// Represents an error that can occur in the application, containing a code, description, and type.
/// </summary>
/// <param name="Code"></param>
/// <param name="Description"></param>
/// <param name="Type"></param>
public sealed record Error(string Code, string Description, ErrorType Type);
