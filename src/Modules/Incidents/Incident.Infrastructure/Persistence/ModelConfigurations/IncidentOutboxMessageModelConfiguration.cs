using Incident.Infrastructure.Persistence.Outbox;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Incident.Infrastructure.Persistence.ModelConfigurations;

public sealed class IncidentOutboxMessageModelConfiguration : IEntityTypeConfiguration<IncidentOutboxMessage>
{
    public void Configure(EntityTypeBuilder<IncidentOutboxMessage> builder)
    {
        builder.ToTable("IncidentOutbox");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Type).IsRequired();
        builder.Property(i => i.Payload).IsRequired();
        builder.OwnsOne(i => i.TenantId, tb => tb.Property(p => p.Value).HasColumnName("TenantId"));
        builder.HasIndex(i => new { i.ProcessedOnUtc, i.NextRetryAtUtc });
    }
}