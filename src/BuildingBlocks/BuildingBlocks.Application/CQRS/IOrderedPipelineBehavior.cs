namespace BuildingBlocks.Application.CQRS;

public interface IOrderedPipelineBehavior
{
    int Order { get; }
}