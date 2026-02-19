using BuildingBlocks.Application.Abstractions.MultiTenancy;
using BuildingBlocks.Application.CQRS;
using BuildingBlocks.Application.Results;

namespace BuildingBlocks.Application.Behaviors;

public sealed class TenantGuardBehavior<TCommand, TResponse>
    : IPipelineBehavior<TCommand, TResponse>, IOrderedPipelineBehavior where TCommand
    : ICommand<TResponse>
{
    public int Order => 20;

    private readonly ITenantProvider _tenantProvider;
    private readonly ITenantStatusReader _tenantStatusReader;

    public TenantGuardBehavior(ITenantProvider tenantProvider, ITenantStatusReader tenantStatusReader)
    {
        _tenantProvider = tenantProvider;
        _tenantStatusReader = tenantStatusReader;
    }


    public async Task<TResponse> Handle(
        TCommand request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantProvider.TenantId;
        var isSuspended = await _tenantStatusReader.IsSuspendedAsync(tenantId, cancellationToken);

        if (isSuspended)
            return CreateFailureResponse(new Error("Tenant.Suspended", "Tenant is suspended.", ErrorType.Forbidden));

        return await next();
    }

    private static TResponse CreateFailureResponse(Error error)
    {
        if (typeof(TResponse) == typeof(Result))
            return (TResponse)(object)Result.Failure(error);

        if (typeof(TResponse).IsGenericType &&
            typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var failureMethod = typeof(TResponse).GetMethod(
                "Failure",
                [typeof(Error)]);

            return failureMethod is null
                ? throw new InvalidOperationException("Result<>.Failure not found.")
                : (TResponse)failureMethod.Invoke(null, [error])!;
        }

        throw new InvalidOperationException(
            $"TenantGuardBehavior can only map to Result/Result<T>. Found {typeof(TResponse).Name}");
    }
}