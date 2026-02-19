namespace BuildingBlocks.Application.Validation;

public interface IValidator<in TRequest>
{
    Task<ValidationResult> ValidateAsync(TRequest request, CancellationToken cancellationToken = default);
}