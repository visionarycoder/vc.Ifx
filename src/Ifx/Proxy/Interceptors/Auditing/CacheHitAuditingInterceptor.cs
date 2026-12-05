namespace vc.Ifx.Proxy.Interceptors.Auditing;

internal sealed class CacheHitAuditingInterceptor(AuditingInterceptor auditor) : IInterceptor
{
    public int Order => 5;

    public async Task<ProxyResponse<T>> InvokeAsync<T>(ProxyContext context, ProxyDelegate<T> next,
        CancellationToken cancellationToken = default)
    {
        if (!context.AuditCacheHits || context.IsAuditInProgress)
            return await next(context, cancellationToken);

        context.IsAuditInProgress = true;
        try
        {
            return await auditor.AuditAsync(context, next, cancellationToken);
        }
        finally
        {
            context.IsAuditInProgress = false;
        }
    }
}
