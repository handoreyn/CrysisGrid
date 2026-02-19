using BuildingBlocks.Domain.Primitives;

namespace BuildingBlocks.Application.Abstractions.MultiTenancy;

public interface ITenantStatusReader
{
    Task<bool> IsSuspendedAsync(TenantId id, CancellationToken cancellationToken);
}