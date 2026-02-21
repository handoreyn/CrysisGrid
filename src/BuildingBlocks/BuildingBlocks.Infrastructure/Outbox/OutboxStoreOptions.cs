namespace BuildingBlocks.Infrastructure.Outbox;

public sealed record OutboxStoreOptions(
    string TableName);