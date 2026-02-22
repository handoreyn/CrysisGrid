namespace BuildingBlocks.Infrastructure.Messaging.Consumers;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class IntegrationHandlerAttribute : Attribute
{
    public string Type { get; }
    public int Version { get; }

    public IntegrationHandlerAttribute(string type, int version)
    {
        Type = type;
        Version = version;
    }
}