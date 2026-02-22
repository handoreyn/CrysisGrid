using BuildingBlocks.Domain.Primitives;

using Incident.Infrastructure.Persistence.Inbox;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Incident.Infrastructure.Persistence.ModelConfigurations;

public sealed class IncidentInboxMessageModelConfiguration : IEntityTypeConfiguration<IncidentInboxMessage>
{
    public void Configure(EntityTypeBuilder<IncidentInboxMessage> builder)
    {
        builder.ToTable("incident_inbox");
        builder.Property(i => i.TenantId)
            .HasConversion(
                v => v.Value,
                v => new TenantId(v))
            .HasColumnName("tenant_id");
        builder.HasKey(b => new { b.TenantId, b.MessageId });
        builder.Property(b => b.MessageId).HasColumnName("message_id");
        builder.Property(b => b.Type).HasColumnName("type").IsRequired();
        builder.Property(b => b.Version).HasColumnName("version");
        builder.Property(b => b.ReceivedOnUtc).HasColumnName("received_on_utc");
    }
}