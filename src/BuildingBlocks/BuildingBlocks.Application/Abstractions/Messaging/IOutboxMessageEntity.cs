namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IOutboxMessageEntity : IOutboxMessage
{
    DateTime? ProccessedOnUtc { get; }
    DateTime? DeadLetteredOnUtc { get; }
    int RetryCount { get; }
    DateTime? NextRetryAtUtc { get; }
    string? LastError { get; }
    DateTime? LockedUntilUtc { get; }
    string? LockedBy { get; }

    void MarkProcessed(DateTime utcNow);
    void MarkFailed(DateTime utcNow, int maxRetry, string error);
    void ReleaseLock();
}