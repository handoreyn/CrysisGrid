namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class OutboxStoreOptions
{
    public string TableName { get; set; } = default!;
}