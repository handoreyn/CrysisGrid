using System.Net.NetworkInformation;

using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Incident.Infrastructure.Persistence.Outbox;

public sealed class IncidentOutboxSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IIntegrationEventMapper _integrationEventMapper;
    private readonly IEventSerializer _eventSerializer;

    public IncidentOutboxSaveChangesInterceptor(
        IIntegrationEventMapper integrationEventMapper,
        IEventSerializer eventSerializer)
    {
        _integrationEventMapper = integrationEventMapper;
        _eventSerializer = eventSerializer;
    }


    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var db = eventData.Context;
        if (db is null) return base.SavingChangesAsync(eventData, result, cancellationToken);

        var domainEvents = CollectDomainEvents(db);
        if (domainEvents.Count == 0) return base.SavingChangesAsync(eventData, result, cancellationToken);

        var integrationEvents = domainEvents.SelectMany(e => _integrationEventMapper.Map(e)).ToList();
        if (integrationEvents.Count == 0) return base.SavingChangesAsync(eventData, result, cancellationToken);

        foreach (var ie in integrationEvents)
        {
            var payload = _eventSerializer.Serialize(ie);
            var outbox = IncidentOutboxMessage.Create(ie, payload);
            db.Set<IncidentOutboxMessage>().Add(outbox);
        }


        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static List<IDomainEvent> CollectDomainEvents(DbContext db)
    {
        var entities = db.ChangeTracker
            .Entries<IHasDomainEvents>()
            .Select(e => e.Entity)
            .ToList();

        var events = entities.SelectMany(e => e.DomainEvents).ToList();

        foreach (var entity in entities)
            entity.ClearDomainEvents();

        return events;
    }

}