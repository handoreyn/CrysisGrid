using Microsoft.Extensions.DependencyInjection;

using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace BuildingBlocks.Application.CQRS;

public sealed class RequestDispatcher(IServiceProvider sp) : IRequestDispatcher
{
    // Cache key: (RequestRuntimeType, ResponseType)
    private static readonly ConcurrentDictionary<(Type RequestType, Type ResponseType), DispatchPlan> Cache = [];

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var responseType = typeof(TResponse);

        var plan = Cache.GetOrAdd((requestType, responseType),
            static key => BuildPlan(key.RequestType, key.ResponseType));

        // Resolve handler + behaviors for this closed generic pair
        var handler = sp.GetRequiredService(plan.HandlerServiceType);

        var behaviors = sp
            .GetServices(plan.BehaviorServiceType)
            .Cast<object>()
            .OrderBy(b => (b as IOrderedPipelineBehavior)?.Order ?? 0)
            .ToArray();

        // handler delegate: () => handler.Handle((TRequest)request, ct)
        RequestHandlerDelegate<TResponse> handlerDelegate =
            () => plan.InvokeHandler<TResponse>(handler, request, cancellationToken);

        // pipeline: reverse to build outer->inner
        for (var i = behaviors.Length - 1; i >= 0; i--)
        {
            var behavior = behaviors[i];
            var next = handlerDelegate;
            handlerDelegate = () => plan.InvokeBehavior<TResponse>(behavior, request, cancellationToken, next);
        }

        return handlerDelegate();
    }

    private static DispatchPlan BuildPlan(Type requestType, Type responseType)
    {
        // IRequestHandler<TRequest, TResponse>
        var handlerServiceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

        // IPipelineBehavior<TRequest, TResponse>
        var behaviorServiceType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, responseType);

        // Compile: (object handler, object request, CancellationToken ct) 
        // => ((IRequestHandler<TReq,TRes>)handler).Handle((TReq)request, ct)
        var handlerInvoker = CompileHandlerInvoker(handlerServiceType, requestType, responseType);

        // Compile: (object behavior, object request, CancellationToken ct, object next) 
        // => ((IPipelineBehavior<TReq,TRes>)behavior).Handle((TReq)request, ct, (RequestHandlerDelegate<TRes>)next)
        var behaviorInvoker = CompileBehaviorInvoker(behaviorServiceType, requestType, responseType);

        return new DispatchPlan(handlerServiceType, behaviorServiceType, handlerInvoker, behaviorInvoker);
    }

    private static Func<object, object, CancellationToken, Task<object>> CompileHandlerInvoker(
        Type handlerServiceType,
        Type requestType,
        Type responseType)
    {
        var handlerParam = Expression.Parameter(typeof(object), "handler");
        var requestParam = Expression.Parameter(typeof(object), "request");
        var ctParam = Expression.Parameter(typeof(CancellationToken), "ct");

        var castHandler = Expression.Convert(handlerParam, handlerServiceType);
        var castRequest = Expression.Convert(requestParam, requestType);

        var handleMethod = handlerServiceType.GetMethod(
            nameof(IRequestHandler<IRequest<object>, object>.Handle),
            [requestType, typeof(CancellationToken)])
                ?? throw new InvalidOperationException($"Handle method not found on {handlerServiceType.FullName}.");

        // ((...handler)).Handle((TReq)request, ct)  => Task<TRes>
        var call = Expression.Call(castHandler, handleMethod, castRequest, ctParam);

        // Convert Task<TRes> to Task<object> by awaiting inside an async wrapper is hard in Expressions,
        // so we compile to Func<object,...,Task<object>> via Task.ContinueWith (safe + fast enough).
        var taskObj = ConvertTaskToObject(call, responseType);

        return Expression.Lambda<Func<object, object, CancellationToken, Task<object>>>(
            taskObj, handlerParam, requestParam, ctParam).Compile();
    }

    private static Func<object, object, CancellationToken, object, Task<object>> CompileBehaviorInvoker(
        Type behaviorServiceType,
        Type requestType,
        Type responseType)
    {
        var behaviorParam = Expression.Parameter(typeof(object), "behavior");
        var requestParam = Expression.Parameter(typeof(object), "request");
        var ctParam = Expression.Parameter(typeof(CancellationToken), "ct");
        var nextParam = Expression.Parameter(typeof(object), "next");

        var castBehavior = Expression.Convert(behaviorParam, behaviorServiceType);
        var castRequest = Expression.Convert(requestParam, requestType);

        var delegateType = typeof(RequestHandlerDelegate<>).MakeGenericType(responseType);
        var castNext = Expression.Convert(nextParam, delegateType);

        var handleMethod = behaviorServiceType.GetMethod(
            nameof(IPipelineBehavior<IRequest<object>, object>.Handle),
            [requestType, typeof(CancellationToken), delegateType])
                ?? throw new InvalidOperationException($"Handle method not found on {behaviorServiceType.FullName}.");

        // behavior.Handle((TReq)request, ct, (RequestHandlerDelegate<TRes>)next) => Task<TRes>
        var call = Expression.Call(castBehavior, handleMethod, castRequest, ctParam, castNext);

        var taskObj = ConvertTaskToObject(call, responseType);

        return Expression.Lambda<Func<object, object, CancellationToken, object, Task<object>>>(
            taskObj, behaviorParam, requestParam, ctParam, nextParam).Compile();
    }

    private static Expression ConvertTaskToObject(Expression taskExpression, Type responseType)
    {
        // taskExpression is Task<TResponse>. We return Task<object> using ContinueWith.
        var taskType = typeof(Task<>).MakeGenericType(responseType);

        if (taskExpression.Type != taskType)
            throw new InvalidOperationException($"Expected {taskType}, got {taskExpression.Type}.");

        var contMethod = taskType.GetMethod(
            nameof(Task<int>.ContinueWith),
            [typeof(Func<,>).MakeGenericType(taskType, typeof(object))])
                ?? throw new InvalidOperationException("ContinueWith method not found.");

        // t => (object)t.Result
        var tParam = Expression.Parameter(taskType, "t");
        var resultProp = Expression.Property(tParam, nameof(Task<int>.Result));
        var boxResult = Expression.Convert(resultProp, typeof(object));
        var selector = Expression.Lambda(boxResult, tParam);

        // ((Task<TRes>)...).ContinueWith(t => (object)t.Result)
        var call = Expression.Call(taskExpression, contMethod, selector);

        // ContinueWith returns Task<object>
        return call;
    }

    private sealed class DispatchPlan
    {
        public Type HandlerServiceType { get; }
        public Type BehaviorServiceType { get; }

        private readonly Func<object, object, CancellationToken, Task<object>> _handlerInvoker;
        private readonly Func<object, object, CancellationToken, object, Task<object>> _behaviorInvoker;

        public DispatchPlan(
            Type handlerServiceType,
            Type behaviorServiceType,
            Func<object, object, CancellationToken, Task<object>> handlerInvoker,
            Func<object, object, CancellationToken, object, Task<object>> behaviorInvoker)
        {
            HandlerServiceType = handlerServiceType;
            BehaviorServiceType = behaviorServiceType;
            _handlerInvoker = handlerInvoker;
            _behaviorInvoker = behaviorInvoker;
        }

        public async Task<TResponse> InvokeHandler<TResponse>(object handler, object request, CancellationToken ct)
        {
            var obj = await _handlerInvoker(handler, request, ct).ConfigureAwait(false);
            return (TResponse)obj;
        }

#pragma warning disable CA1068 // CancellationToken parameters must come last
        public async Task<TResponse> InvokeBehavior<TResponse>(
                object behavior,
                object request,
                CancellationToken ct, object next)
#pragma warning restore CA1068 // CancellationToken parameters must come last
        {
            var obj = await _behaviorInvoker(behavior, request, ct, next).ConfigureAwait(false);
            return (TResponse)obj;
        }
    }
}