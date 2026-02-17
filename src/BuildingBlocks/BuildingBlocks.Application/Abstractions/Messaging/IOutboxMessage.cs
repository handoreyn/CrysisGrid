namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IOutboxMessage
{
    Guid Id { get; }
    DateTime OccurredOn { get; }
    string EventType { get; }
    string Payload { get; }
}