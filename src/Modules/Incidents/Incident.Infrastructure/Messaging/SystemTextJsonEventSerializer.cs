using System.Text.Json;

using BuildingBlocks.Application.Abstractions.Messaging;

namespace Incident.Infrastructure.Messaging;

public sealed class SystemTextJsonEventSerializer : IEventSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public string Serialize(IIntegrationEvent integrationEvent)
        => JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), Options);
}