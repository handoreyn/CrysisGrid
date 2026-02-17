namespace BuildingBlocks.Domain;

/// <inheritdoc cref="IDateTimeProvider"/>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}