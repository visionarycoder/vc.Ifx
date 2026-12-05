using vc.Ifx.Pipeline;
using vc.Ifx.Proxy;

namespace vc.Ifx;

/// <summary>A policy boundary around a request continuation.</summary>
public interface IInterceptor
{
    /// <summary>Lower values run first. Equal values preserve registration order.</summary>
    int Order { get; }

    /// <summary>True if this policy owns retry or resilience for typed requests.</summary>
    bool HandlesRequestResilience => false;

    /// <summary>Override for transport policies. Request-only policies forward the call.</summary>
    Task<ProxyResponse<T>> InvokeAsync<T>(ProxyContext context, ProxyDelegate<T> next, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        cancellationToken.ThrowIfCancellationRequested();
        return next(context, cancellationToken);
    }

    /// <summary>Override for typed policies that do not need cancellation.</summary>
    Task<TResponse> InvokeAsync<TRequest, TResponse>(TRequest request, Func<TRequest, Task<TResponse>> next)
        where TRequest : IRequest<TResponse>
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(next);
        return next(request);
    }

    /// <summary>Bridges legacy interceptors while forwarding cancellation to the continuation.</summary>
    Task<TResponse> InvokeAsync<TRequest, TResponse>(TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> next, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        PipelineGuard.Call(request, next, cancellationToken);
        return InvokeAsync<TRequest, TResponse>(request, item =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return next(item, cancellationToken);
        });
    }
}
