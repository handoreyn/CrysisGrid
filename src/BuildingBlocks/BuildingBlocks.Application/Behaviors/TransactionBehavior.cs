using BuildingBlocks.Application.Abstractions.Persistence;
using BuildingBlocks.Application.CQRS;

namespace BuildingBlocks.Application.Behaviors;

public sealed class TransactionBehavior<TCommand, TResponse>
    : IPipelineBehavior<TCommand, TResponse>,
    IOrderedPipelineBehavior
    where TCommand : ICommand<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    public int Order => 90;

    public TransactionBehavior(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }


    public async Task<TResponse> Handle(TCommand request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return response;
    }
}