namespace BuildingBlocks.Application.Validation;

public sealed class ValidationResult
{
    private readonly List<ValidationFailure> _errors = [];

    public IReadOnlyCollection<ValidationFailure> Errors => _errors;
    public bool IsValid => _errors.Count == 0;

    public static ValidationResult Success() => new();
    public static ValidationResult Failure(IEnumerable<ValidationFailure> errors)
    {
        var result = new ValidationResult();
        result._errors.AddRange(errors);
        return result;
    }

    public void Add(string property, string message, string? code = null)
        => _errors.Add(new ValidationFailure(property, message, code));
}