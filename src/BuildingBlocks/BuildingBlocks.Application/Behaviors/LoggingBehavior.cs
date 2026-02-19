using System.Diagnostics;

using BuildingBlocks.Application.Abstractions.MultiTenancy;
using BuildingBlocks.Application.CQRS;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Domain.Primitives;

using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Application.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>
: IPipelineBehavior<TRequest, TResponse>, IOrderedPipelineBehavior
where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    private readonly ITenantProvider _tenantProvider;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger, ITenantProvider tenantProvider)
    {
        _logger = logger;
        _tenantProvider = tenantProvider;
    }

    public int Order => 30;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        TenantId tenantId = _tenantProvider.TenantId;
        using var scope = _logger.BeginScope(new Dictionary<string, object?>
        {
            ["RequestName"] = requestName,
            ["TenantId"] = tenantId,
            ["TraceId"] = Activity.Current?.TraceId,
            ["SpanId"] = Activity.Current?.SpanId
        });

        var sw = Stopwatch.StartNew();
        _logger.LogInformation("Handling request {RequestName}", requestName);

        try
        {
            var response = await next();
            sw.Stop();

            if (TryGetResultFailure(response, out var error))
            {
                _logger.LogWarning(
                    "Request {RequestName} failed in {ElapsedMs}ms. ErrorCode={ErrorCode} ErrorType={ErrorType}",
                    requestName,
                    sw.ElapsedMilliseconds,
                    error!.Code,
                    error.Type
                );
            }
            else
            {
                _logger.LogInformation("Request {RequestName} handled in {ElapsedMs}ms",
                requestName,
                sw.ElapsedMilliseconds);
            }

            return response;
        }
        catch
        {
            sw.Stop();
            _logger.LogError(
                "Request {RequestName} threw an exception after {ElapsedMs}ms",
                requestName,
                sw.ElapsedMilliseconds);

            throw;
        }
    }

    private static bool TryGetResultFailure(TResponse response, out Error? error)
    {
        if (response is Result r)
        {
            error = r.Error;
            return r.IsFailure;
        }

        var type = response?.GetType();
        if (type is not null && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var isFailureProp = type.GetProperty(nameof(Result.IsFailure));
            var errorProp = type.GetProperty(nameof(Result.Error));

            if (isFailureProp?.PropertyType == typeof(bool))
            {
                var isFailure = (bool)isFailureProp.GetValue(response)!;
                error = errorProp?.GetValue(response) as Error;
                return isFailure;
            }
        }

        error = null;
        return false;
    }
}