using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace BuildingBlocks.Infrastructure.Messaging.Consumers;

public abstract class InboxTransactionalHandler<TDbContext, TInbox> : IIntegrationMessageHandler
    where TDbContext : DbContext
    where TInbox : class
{
    protected readonly TDbContext Db;
    protected InboxTransactionalHandler(TDbContext db) => Db = db;
    public async Task HandleAsync(IntegrationMessage message, CancellationToken cancellationToken)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await HandleCoreAsync(message, cancellationToken);
            Db.Set<TInbox>().Add(CreateInbox(message));

            await Db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }
        catch(DbUpdateConcurrencyException ex) when (IsUniqueViolation(ex))
        {
            await tx.RollbackAsync(cancellationToken);
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }

    protected abstract Task HandleCoreAsync(IntegrationMessage message, CancellationToken cancellationToken);
    protected abstract TInbox CreateInbox(IntegrationMessage message);

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException is PostgresException pg && pg.SqlState == PostgresErrorCodes.UniqueViolation;
}