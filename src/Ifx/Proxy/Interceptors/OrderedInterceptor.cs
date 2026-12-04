using vc.Ifx.Pipeline;

namespace vc.Ifx.Proxy.Interceptors;

/// <summary>Overrides order for an existing policy without changing its behavior.</summary>
public sealed class OrderedInterceptor<TInner>(TInner inner, int order) : IInterceptor where TInner : class, IInterceptor
{
    private readonly TInner inner = inner ?? throw new ArgumentNullException(nameof(inner));

    public int Order => order;
    public bool HandlesRequestResilience => inner.HandlesRequestResilience;

    public Task<ProxyResponse<T>> InvokeAsync<T>(ProxyContext context, ProxyDelegate<T> next, CancellationToken cancellationToken = default)
        => inner.InvokeAsync(context, next, cancellationToken);

    public Task<TResponse> InvokeAsync<TRequest, TResponse>(TRequest request, Func<TRequest, Task<TResponse>> next)
        where TRequest : IRequest<TResponse> => inner.InvokeAsync(request, next);

    public Task<TResponse> InvokeAsync<TRequest, TResponse>(TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> next, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse> => inner.InvokeAsync(request, next, cancellationToken);
}
