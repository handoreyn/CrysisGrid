using System.Reflection;

using Incident.Infrastructure.Persistence.Inbox;
using Incident.Infrastructure.Persistence.Outbox;

using Microsoft.EntityFrameworkCore;

namespace Incident.Infrastructure.Persistence;

public sealed class IncidentDbContext : DbContext
{
    public DbSet<IncidentOutboxMessage> OutboxMessages => Set<IncidentOutboxMessage>();
    public DbSet<IncidentInboxMessage> InboxMessages => Set<IncidentInboxMessage>();

    public IncidentDbContext(DbContextOptions<IncidentDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}