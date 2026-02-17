namespace BuildingBlocks.Domain;

/// <summary>
/// Represents a strongly typed identifier that encapsulates a Guid value.
/// This is used to create more meaningful and type-safe identifiers in the domain model,
/// improving code readability and reducing the likelihood of mixing up different types of identifiers.
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="Value"></param>
public abstract record StronglyTypedId
{
    /// <summary>
    /// Gets the underlying Guid value of the strongly typed identifier.
    /// </summary>
    public Guid Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="StronglyTypedId"/> record with the specified Guid value.
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException"></exception>
    protected StronglyTypedId(Guid value)
    {
        if (value == Guid.Empty) throw new ArgumentException("The identifier value cannot be empty.", nameof(value));

        Value = value;
    }

    /// <summary>
    /// Returns a string representation of the strongly typed identifier.
    /// </summary>
    /// <returns>string</returns>
    public override string ToString() => Value.ToString();

    /// <summary>
    /// Defines an implicit conversion from the strongly typed identifier to a Guid
    /// allowing for seamless usage of the underlying Guid value when needed.  
    /// </summary>
    /// <param name="id"></param>
    public static implicit operator Guid(StronglyTypedId id) => id.Value;
}