namespace BuildingBlocks.Domain.Primitives;

public sealed record TenantId(Guid Value) : StronglyTypedId(Value);