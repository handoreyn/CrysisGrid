namespace BuildingBlocks.Application.Validation;

public sealed record ValidationFailure(
    string Property,
    string Message,
    string? Code = null
);