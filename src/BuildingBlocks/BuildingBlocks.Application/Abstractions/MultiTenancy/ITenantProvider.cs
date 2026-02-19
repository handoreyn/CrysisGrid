using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Application.Abstractions.MultiTenancy;

public interface ITenantProvider
{
    TenantId TenantId { get; }
}