namespace BuildingBlocks.Domain;

/// <summary>
/// Represents a strongly typed identifier that encapsulates a Guid value.
/// This is used to create more meaningful and type-safe identifiers in the domain model,
/// improving code readability and reducing the likelihood of mixing up different types of identifiers.
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="Value"></param>
public abstract record StronglyTypedId<T>(Guid Value)
{
    public override string ToString() => Value.ToString();
}