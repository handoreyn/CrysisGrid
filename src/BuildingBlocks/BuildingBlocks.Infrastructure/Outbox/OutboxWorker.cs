using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain.Primitives;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Infrastructure.Outbox;

public interface IMessageBus
{
    Task PublishAsync(
        Guid messsageId,
        TenantId tenantId,
        string type,
        int version,
        string payload,
        CancellationToken cancellationToken);
}

public sealed class OutboxWorker<TOutbox> : BackgroundService where TOutbox : class, IOutboxMessageEntity
{
    private readonly IOutboxStore<TOutbox> _store;
    private readonly IMessageBus _bus;
    private readonly ILogger<OutboxWorker<TOutbox>> _logger;
    private readonly OutboxWorkerOptions _options;
    private readonly string _instanceId = $"{Environment.MachineName}:{Guid.NewGuid()}";

    public OutboxWorker(
        IOutboxStore<TOutbox> store,
        IMessageBus bus,
        IOptions<OutboxWorkerOptions> options,
        ILogger<OutboxWorker<TOutbox>> logger)
    {
        _store = store;
        _bus = bus;
        _logger = logger;
        _options = options.Value;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var didWork = false;
            {
                try
                {
                    didWork = await ProcessBatchAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Outbox worker loop error.");
                }

                if (!didWork) await Task.Delay(_options.PollIntervalMs, stoppingToken);
            }
        }
    }

    private async Task<bool> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var leaseUntil = now.AddSeconds(_options.LeaseSeconds);

        var claimed = await _store.ClaimAsync(
            nowUtc: now,
            leaseUntilUtc: leaseUntil,
            lockedBy: _instanceId,
            batchSize: _options.BatchSize,
            cancellationToken: cancellationToken);

        if (claimed.Count == 0) return false;

        foreach (var msg in claimed)
        {
            try
            {
                await _bus.PublishAsync(msg.Id, msg.TenantId, msg.Type, msg.Version, msg.Payload, cancellationToken);
                msg.MarkProcessed(DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                msg.MarkFailed(DateTime.UtcNow, _options.MaxRetryCount, ex.ToString());
            }
            finally
            {
                msg.ReleaseLock();
            }

        }
        await _store.SaveAsync(cancellationToken);
        return true;
    }
}