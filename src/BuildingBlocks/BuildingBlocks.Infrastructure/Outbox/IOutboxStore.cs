using BuildingBlocks.Application.Abstractions.Messaging;
namespace BuildingBlocks.Infrastructure.Outbox;

public interface IOutboxStore<TOutbox> where TOutbox : class, IOutboxMessageEntity
{
    Task<IReadOnlyList<TOutbox>> ClaimAsync(
        DateTime nowUtc,
        DateTime leaseUntilUtc,
        string lockedBy,
        int batchSize,
        CancellationToken cancellationToken);

    Task SaveAsync(CancellationToken cancellationToken);
}