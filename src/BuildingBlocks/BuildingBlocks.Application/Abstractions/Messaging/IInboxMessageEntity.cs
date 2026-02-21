namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IInboxMessageEnttiy
{
    Guid MessageId { get; }
    DateTime ReceivedOnUtc { get; }
    string Type { get; }
    int Version { get; }
}