using BuildingBlocks.Domain.Primitives;
using Incident.Infrastructure.Persistence.Outbox;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Incident.Infrastructure.Persistence.ModelConfigurations;

public sealed class IncidentOutboxMessageModelConfiguration : IEntityTypeConfiguration<IncidentOutboxMessage>
{
    public void Configure(EntityTypeBuilder<IncidentOutboxMessage> builder)
    {
        builder.ToTable("incident_outbox");

        // TenantId must be a scalar-mapped property (not OwnsOne) to participate in the PK.
        builder.Property(i => i.TenantId)
            .HasConversion(
                v => v.Value,
                v => new TenantId(v))
            .HasColumnName("tenant_id");

        builder.Property(i => i.Id).HasColumnName("id");

        builder.HasKey(i => new { i.TenantId, i.Id });

        builder.Property(i => i.OccurredOnUtc).HasColumnName("occurred_on_utc");
        builder.Property(i => i.Type).IsRequired().HasColumnName("type");
        builder.Property(i => i.Version).HasColumnName("version");
        builder.Property(i => i.Payload).IsRequired().HasColumnName("payload");

        builder.Property(i => i.ProcessedOnUtc).HasColumnName("processed_on_utc");
        builder.Property(i => i.DeadLetteredOnUtc).HasColumnName("dead_lettered_on_utc");
        builder.Property(i => i.RetryCount).HasColumnName("retry_count");
        builder.Property(i => i.NextRetryAtUtc).HasColumnName("next_retry_at_utc");
        builder.Property(i => i.LastError).HasColumnName("last_error");
        builder.Property(i => i.LockedUntilUtc).HasColumnName("locked_until_utc");
        builder.Property(i => i.LockedBy).HasColumnName("locked_by");

        builder.HasIndex(i => new { i.ProcessedOnUtc, i.DeadLetteredOnUtc, i.NextRetryAtUtc })
            .HasDatabaseName("ix_incident_outbox_pending");
    }
}