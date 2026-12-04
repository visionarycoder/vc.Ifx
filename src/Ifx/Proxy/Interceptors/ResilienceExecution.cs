using Polly;

namespace vc.Ifx.Proxy.Interceptors;

internal static class ResilienceExecution
{
    internal static Task<T> ExecuteAsync<T>(ResiliencePipeline pipeline, Func<CancellationToken, Task<T>> next,
        CancellationToken cancellationToken) => pipeline.ExecuteAsync(token =>
    {
        token.ThrowIfCancellationRequested();
        return new ValueTask<T>(next(token));
    }, cancellationToken).AsTask();
}
