using BuildingBlocks.Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class EfPostgresOutboxStore<TDbContext, TOutbox> : IOutboxStore<TOutbox>
    where TDbContext : DbContext
    where TOutbox : class, IOutboxMessageEntity
{
    private readonly TDbContext _dbContext;
    private readonly OutboxStoreOptions _options;

    public EfPostgresOutboxStore(TDbContext dbContext, OutboxStoreOptions options)
    {
        _dbContext = dbContext;
        _options = options;
    }

    public async Task<IReadOnlyList<TOutbox>> ClaimAsync(
        DateTime nowUtc,
        DateTime leaseUntilUtc,
        string lockedBy,
        int batchSize,
        CancellationToken cancellationToken)
    {
        var sql = $@"
            WITH cte AS (
                SELECT id
                FROM {_options.TableName}
                WHERE processed_on_utc IS NULL
                    AND dead_lettered_on_utc IS NULL
                    AND (next_retry_at_utc IS NULL OR next_retry_at_utc <= @nowUtc)
                    AND (locked_until_utc is NULL OR locked_until_utc <= @notUtc)
                ORDER BU occured_on_tc
                FOR UPDATE SKIP LOCKED
                LIMIT {batchSize}
            )

            UPDATE {_options.TableName} o
            SET locked_until_utc = @leaseUntilUtc,
                locked_by = @lockedBy
            FROM cte
            WHERE o.id = cte.id
            RETURNING o.*;
        ";

        var claimed = await _dbContext.Set<TOutbox>().Raw
            .FromSqlRaw(sql,
                new NpgsqlParameter("nowUtc", nowUtc),
                new NpgsqlParameter("leaseUntilUtc", leaseUntilUtc),
                new NpgsqlParameter("lockedBy", lockedBy))
            .ToListAsync(cancellationToken);

        throw new NotImplementedException();
    }

    public Task SaveAsync(CancellationToken cancellationToken)
        => _dbContext.SaveChangesAsync(cancellationToken);

}