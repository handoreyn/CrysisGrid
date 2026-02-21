namespace BuildingBlocks.Infrastructure.Outbox;

public sealed record OutboxWorkerOptions(
    int BatchSize = 50,
    int PollIntervalMs = 1000,
    int MaxRetryCount = 10,
    int LeaseSeconds = 30);