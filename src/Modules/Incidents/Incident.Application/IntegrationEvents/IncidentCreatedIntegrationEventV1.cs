using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain.Primitives;

namespace Incident.Application.IntegrationEvents;

public sealed record IncidentCreatedIntegrationEventV1(
    TenantId TenantId,
    Guid IncidentId,
    string Title
) : IntegrationEvent(TenantId, Version: 1);
