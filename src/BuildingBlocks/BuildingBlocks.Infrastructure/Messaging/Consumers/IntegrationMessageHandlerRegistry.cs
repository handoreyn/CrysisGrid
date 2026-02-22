using System.Reflection;

namespace BuildingBlocks.Infrastructure.Messaging.Consumers;

public sealed class IntegrationHandlerRegistry
{
    private readonly Dictionary<(string Type, int Version), Type> _map = [];

    public IntegrationHandlerRegistry(params Assembly[] assembliesToScan)
    {
        if (assembliesToScan is null || assembliesToScan.Length == 0)
            throw new ArgumentException("At least one assembly must be provided.", nameof(assembliesToScan));

        foreach (var t in assembliesToScan.SelectMany(t => t.GetTypes()))
        {
            if (t.IsAbstract || t.IsInterface) continue;
            if (!typeof(IIntegrationMessageHandler).IsAssignableFrom((t))) continue;

            var attr = t.GetCustomAttribute<IntegrationHandlerAttribute>();
            if (attr is null) continue;

            var key = (attr.Type, attr.Version);
            if (!_map.TryAdd(key, t))
                throw new InvalidOperationException($"Duplicate integration handler for {key.Type} v{key.Version}.");
        }
    }

    public bool TryGet(string type, int version, out Type handlerType)
        => _map.TryGetValue((type, version), out handlerType!);
}