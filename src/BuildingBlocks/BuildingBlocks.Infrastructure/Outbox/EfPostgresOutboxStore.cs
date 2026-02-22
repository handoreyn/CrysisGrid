using BuildingBlocks.Application.Abstractions.Messaging;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Npgsql;

namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class EfPostgresOutboxStore<TDbContext, TOutbox>
    : IOutboxStore<TOutbox>
    where TDbContext : DbContext
    where TOutbox : class, IOutboxMessageEntity
{
    private readonly TDbContext _db;
    private readonly OutboxStoreOptions _opt;

    public EfPostgresOutboxStore(TDbContext db, IOptions<OutboxStoreOptions> opt)
    {
        _db = db;
        _opt = opt.Value;
    }

    public async Task<IReadOnlyList<TOutbox>> ClaimAsync(
        DateTime nowUtc,
        DateTime leaseUntilUtc,
        string lockedBy,
        int batchSize,
        CancellationToken ct)
    {
        // Column isimlerini entity mapping’inle uyumlu tutmalısın (snake_case önerdim).
        // TableName modülden geliyor.
        var sql = $@"
            WITH cte AS (
                SELECT tenant_id, id
                FROM {_opt.TableName}
                WHERE processed_on_utc IS NULL
                    AND dead_lettered_on_utc IS NULL
                    AND (next_retry_at_utc IS NULL OR next_retry_at_utc <= @nowUtc)
                    AND (locked_until_utc IS NULL OR locked_until_utc <= @nowUtc)
                ORDER BY occurred_on_utc
                FOR UPDATE SKIP LOCKED
                LIMIT {batchSize})

            UPDATE {_opt.TableName} o
            SET locked_until_utc = @leaseUntilUtc,
            locked_by = @lockedBy
            FROM cte
            WHERE o.tenant_id = cte.tenant_id
              AND o.id = cte.id
            RETURNING o.*;
        ";

        var claimed = await _db.Set<TOutbox>().FromSqlRaw(sql,
                new NpgsqlParameter("nowUtc", nowUtc),
                new NpgsqlParameter("leaseUntilUtc", leaseUntilUtc),
                new NpgsqlParameter("lockedBy", lockedBy))
            .ToListAsync(ct);

        return claimed;
    }

    public Task SaveAsync(CancellationToken cancellationToken)
        => _db.SaveChangesAsync(cancellationToken);
}