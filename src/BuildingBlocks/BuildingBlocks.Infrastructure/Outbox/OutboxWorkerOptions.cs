namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class OutboxWorkerOptions
{
    public int BatchSize { get; set; } = 50;
    public int PollIntervalMs { get; set; } = 1000;
    public int MaxRetryCount { get; set; } = 10;
    public int LeaseSeconds { get; set; } = 30;
}