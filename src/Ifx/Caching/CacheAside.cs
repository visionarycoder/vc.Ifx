namespace vc.Ifx.Caching;

/// <summary>Coordinates lookup, cancellation, and publication. A cached null is still a hit.</summary>
internal static class CacheAside
{
    internal static async Task<(bool Hit, T Value)> GetOrCreateAsync<T>(
        Task<(bool Hit, T Value)> lookup, Func<CancellationToken, Task<T>> create,
        Func<T, CancellationToken, Task> store, CancellationToken cancellationToken)
    {
        var entry = await lookup.ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        if (entry.Hit) return entry;

        var value = await create(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        await store(value, cancellationToken).ConfigureAwait(false);
        return (false, value);
    }
}
