using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace vc.Ifx;

public static class InterceptorServiceCollectionExtensions
{
    /// <summary>Register one policy per implementation type. The first registration selects its lifetime.</summary>
    public static IServiceCollection AddInterceptor<TInterceptor>(this IServiceCollection services,
        ServiceLifetime lifetime = ServiceLifetime.Transient) where TInterceptor : class, IInterceptor
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddEnumerable(ServiceDescriptor.Describe(typeof(IInterceptor), typeof(TInterceptor), lifetime));
        return services;
    }
}
