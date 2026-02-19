using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace BuildingBlocks.Application.CQRS;

public sealed class RequestDispatcher : IRequestDispatcher
{
    private readonly IServiceProvider _sp;

    private static readonly ConcurrentDictionary<(Type RequestType, Type ResponseType), DispatchPlan> _cache = new();

    public RequestDispatcher(IServiceProvider sp)
    {
        _sp = sp;
    }

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));

        var requestType = request.GetType();
        var responseType = typeof(TResponse);

        var plan = _cache.GetOrAdd((requestType, responseType),
            static key => BuildPlan(key.RequestType, key.ResponseType));

        var handler = _sp.GetRequiredService(plan.HandlerServiceType);

        var behaviors = _sp
            .GetServices(plan.BehaviorServiceType)
            .Cast<object>()
            .OrderBy(b => (b as IOrderedPipelineBehavior)?.Order ?? 0)
            .ToArray();

        RequestHandlerDelegate<TResponse> handlerDelegate =
            () => plan.InvokeHandler<TResponse>(handler, request, cancellationToken);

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
        var handlerServiceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);
        var behaviorServiceType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, responseType);

        var handlerInvoker = CompileHandlerInvoker(handlerServiceType, requestType, responseType);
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
            new[] { requestType, typeof(CancellationToken) });

        if (handleMethod is null)
            throw new InvalidOperationException($"Handle method not found on {handlerServiceType.FullName}.");

        var call = Expression.Call(castHandler, handleMethod, castRequest, ctParam);

        return CompileTaskToObject(call, responseType, handlerParam, requestParam, ctParam);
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
            new[] { requestType, typeof(CancellationToken), delegateType });

        if (handleMethod is null)
            throw new InvalidOperationException($"Handle method not found on {behaviorServiceType.FullName}.");

        var call = Expression.Call(castBehavior, handleMethod, castRequest, ctParam, castNext);

        var behaviorInvoker = CompileTaskToObjectWithNext(call, responseType, behaviorParam, requestParam, ctParam, nextParam);
        return behaviorInvoker;
    }

    private static Func<object, object, CancellationToken, Task<object>> CompileTaskToObject(
        Expression call,
        Type responseType,
        ParameterExpression p1,
        ParameterExpression p2,
        ParameterExpression p3)
    {
        var taskObjExpr = ConvertTaskToObject(call, responseType);

        return Expression.Lambda<Func<object, object, CancellationToken, Task<object>>>(
            taskObjExpr, p1, p2, p3).Compile();
    }

    private static Func<object, object, CancellationToken, object, Task<object>> CompileTaskToObjectWithNext(
        Expression call,
        Type responseType,
        ParameterExpression p1,
        ParameterExpression p2,
        ParameterExpression p3,
        ParameterExpression p4)
    {
        var taskObjExpr = ConvertTaskToObject(call, responseType);

        return Expression.Lambda<Func<object, object, CancellationToken, object, Task<object>>>(
            taskObjExpr, p1, p2, p3, p4).Compile();
    }

    private static Expression ConvertTaskToObject(Expression taskExpression, Type responseType)
    {
        var taskType = typeof(Task<>).MakeGenericType(responseType);

        if (taskExpression.Type != taskType)
            throw new InvalidOperationException($"Expected {taskType}, got {taskExpression.Type}.");

        var continueWith = taskType.GetMethod(
            nameof(Task<int>.ContinueWith),
            new[] { typeof(Func<,>).MakeGenericType(taskType, typeof(object)) });

        if (continueWith is null)
            throw new InvalidOperationException("ContinueWith method not found.");

        var tParam = Expression.Parameter(taskType, "t");
        var resultProp = Expression.Property(tParam, nameof(Task<int>.Result));
        var boxResult = Expression.Convert(resultProp, typeof(object));
        var selector = Expression.Lambda(boxResult, tParam);

        return Expression.Call(taskExpression, continueWith, selector);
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
            => (TResponse)await _handlerInvoker(handler, request, ct).ConfigureAwait(false);

        public async Task<TResponse> InvokeBehavior<TResponse>(object behavior, object request, CancellationToken ct, object next)
            => (TResponse)await _behaviorInvoker(behavior, request, ct, next).ConfigureAwait(false);
    }
}