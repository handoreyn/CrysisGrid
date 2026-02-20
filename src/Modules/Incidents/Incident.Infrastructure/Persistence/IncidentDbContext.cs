using Incident.Infrastructure.Persistence.Outbox;

using Microsoft.EntityFrameworkCore;

namespace Incident.Infrastructure.Persistence;

public sealed class IncidentDbContext : DbContext
{
    public DbSet<IncidentOutboxMessage> OutboxMessages => Set<IncidentOutboxMessage>();

    public IncidentDbContext(DbContextOptions<IncidentDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}