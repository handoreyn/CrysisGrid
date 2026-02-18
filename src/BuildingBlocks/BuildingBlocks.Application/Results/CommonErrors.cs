namespace BuildingBlocks.Application.Results;

public static class CommonErrors
{
    public static Error DomainViolation(string message)
        => new("Domain.Violation", message, ErrorType.Conflict);

    public static Error Validation(string message)
        => new("Validation.Error", message, ErrorType.Validation);

    public static Error Unauthorized(string message = "Unauthorized")
        => new("Auth.Unauthorized", message, ErrorType.Unauthorized);
    
    public static Error Forbidden(string message = "Forbidden")
        => new("Auth.Forbidden", message, ErrorType.Forbidden);

    public static Error NotFound(string message = "Not Found")
        => new("App.NotFound", message, ErrorType.NotFound);

    public static Error Failure(string message = "An error occurred")
        => new("App.Failure", message, ErrorType.Failure);
}