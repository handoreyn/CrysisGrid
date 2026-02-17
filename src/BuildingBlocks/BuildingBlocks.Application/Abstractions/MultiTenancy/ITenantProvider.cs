namespace BuildingBlocks.Application.Abstractions.MultiTenancy;

public interface ITenantProvider
{
    Guid TenantId { get; }
}