namespace vc.Ifx.Proxy;

/// <summary>
/// Default implementation of the proxy pipeline that executes interceptors in order.
/// </summary>
/// <param name="interceptors">The collection of interceptors to execute.</param>
/// <param name="transport">The transport implementation for sending requests.</param>
public sealed class DefaultProxyPipeline(IEnumerable<IInterceptor> interceptors, IProxyTransport transport) : IProxyPipeline
{
    private readonly IReadOnlyList<IInterceptor> orderedInterceptors = InterceptorOrder.Snapshot(interceptors);
    private readonly IProxyTransport transport = transport ?? throw new ArgumentNullException(nameof(transport));

    /// <summary>
    /// Sends a request through the pipeline and returns a response.
    /// </summary>
    /// <typeparam name="T">The type of the response data.</typeparam>
    /// <param name="context">The proxy context containing request information.</param>
    /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation with the response.</returns>
    public Task<ProxyResponse<T>> SendAsync<T>(ProxyContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        // Build the pipeline by wrapping interceptors around the transport
        cancellationToken.ThrowIfCancellationRequested();
        ProxyDelegate<T> terminal = (ctx, ct) => transport.SendCoreAsync<T>(ctx, ct);
        // Wrap each interceptor around the previous delegate (reverse order for proper execution)
        foreach (IInterceptor interceptor in orderedInterceptors.Reverse())
        {
            ProxyDelegate<T> next = terminal;
            terminal = (ctx, ct) => interceptor.InvokeAsync<T>(ctx, next, ct);
        }
        return terminal(context, cancellationToken);
    }
}
