using System.Collections;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Net.NetworkInformation;

using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Domain;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Incident.Infrastructure.Persistence.Outbox;

public sealed class IncidentOutboxSaveChangesInterceptor : SaveChangesInterceptor
{
    private sealed record MapperPlan(
        Type MapperInterfaceType,
        Type EnumerableServiceType,
        Func<object, IDomainEvent, IEnumerable<IIntegrationEvent>> Invoker);
    private static readonly ConcurrentDictionary<Type, MapperPlan> PlanCache = [];

    private readonly IServiceProvider _serviceProvider;
    private readonly IEventSerializer _eventSerializer;

    public IncidentOutboxSaveChangesInterceptor(IEventSerializer eventSerializer, IServiceProvider serviceProvider)
    {
        _eventSerializer = eventSerializer;
        _serviceProvider = serviceProvider;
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

        foreach (var ie in domainEvents.SelectMany(o => MapToIntegrationEvents(o)))
        {
            var payload = _eventSerializer.Serialize(ie);
            db.Set<IncidentOutboxMessage>().Add(IncidentOutboxMessage.Create(ie, payload));
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private IEnumerable<IIntegrationEvent> MapToIntegrationEvents(IDomainEvent domainEvent)
    {
        var plan = PlanCache.GetOrAdd(domainEvent.GetType(), static det => BuildPlan(det));

        var resolved = _serviceProvider.GetService(plan.EnumerableServiceType);
        if (resolved is not IEnumerable mappersEnumerable) yield break;

        var enumerator = mappersEnumerable.GetEnumerator();
        if (!enumerator.MoveNext()) yield break;

        try
        {
            do
            {
                var mapperInstance = enumerator.Current;
                var events = plan.Invoker(mapperInstance, domainEvent);

                foreach (var ie in events) yield return ie;
            } while (enumerator.MoveNext());
        }
        finally
        {
            (enumerator as IDisposable)?.Dispose();
        }
    }

    private static MapperPlan BuildPlan(Type domainEventType)
    {
        var mapperInterfaceType = typeof(IIntegrationEventMapper<>).MakeGenericType(domainEventType);
        var enumerableServiceType = typeof(IEnumerable<>).MakeGenericType(mapperInterfaceType);

        var invoker = CompileInvoker(mapperInterfaceType, domainEventType);

        return new MapperPlan(mapperInterfaceType, enumerableServiceType, invoker);
    }

    private static Func<object, IDomainEvent, IEnumerable<IIntegrationEvent>> CompileInvoker(
        Type mapperInterfaceType,
        Type domainEventType)
    {
        var mapperParam = Expression.Parameter(typeof(object), "mapper");
        var domainEventParam = Expression.Parameter(typeof(IDomainEvent), "domainEvent");

        var castMapper = Expression.Convert(mapperParam, mapperInterfaceType);
        var castDomainEvent = Expression.Convert(domainEventParam, mapperInterfaceType);

        var mapMethod = mapperInterfaceType.GetMethod("Map", [domainEventType])
            ?? throw new InvalidOperationException($"Map method not found on {mapperInterfaceType.FullName}");

        var call = Expression.Call(castMapper, mapMethod, castDomainEvent);

        return Expression.Lambda<Func<object, IDomainEvent, IEnumerable<IIntegrationEvent>>>(
            call, mapperParam, domainEventParam)
            .Compile();
    }

    private static List<IDomainEvent> CollectDomainEvents(DbContext db)
    {
        var entries = db.ChangeTracker.Entries<IHasDomainEvents>();

        if (!entries.Any()) return [];

        var entities = new List<IHasDomainEvents>();
        var estimatedCount = 0;

        foreach (var entry in entries)
        {
            var entity = entry.Entity;

            var domainEvents = entity.DomainEvents;
            if (domainEvents is null || domainEvents.Count == 0) continue;

            entities.Add(entity);
            estimatedCount += domainEvents.Count;
        }

        if (entities.Count == 0) return [];
        var events = new List<IDomainEvent>(capacity: estimatedCount);
        foreach (var entity in entities)
        {
            foreach (var e in entity.DomainEvents) events.Add(e);
            entity.ClearDomainEvents();
        }
        return events;
    }

}