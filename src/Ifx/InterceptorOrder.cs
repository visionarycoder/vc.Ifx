namespace vc.Ifx;

internal static class InterceptorOrder
{
    internal static IInterceptor[] Snapshot(IEnumerable<IInterceptor> interceptors)
    {
        ArgumentNullException.ThrowIfNull(interceptors);
        var snapshot = interceptors.ToArray();
        if (Array.IndexOf(snapshot, null) >= 0)
            throw new ArgumentException("Interceptors cannot contain null.", nameof(interceptors));

        return snapshot.OrderBy(item => item.Order).ToArray();
    }
}
