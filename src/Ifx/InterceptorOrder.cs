namespace vc.Ifx;

internal static class InterceptorOrder
{
    internal static IInterceptor[] Snapshot(IEnumerable<IInterceptor> interceptors)
    {
        ArgumentNullException.ThrowIfNull(interceptors);
        return interceptors.OrderBy(item => item?.Order ??
            throw new ArgumentException("Interceptors cannot contain null.", nameof(interceptors))).ToArray();
    }
}
