using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace vc.Ifx.Proxy;

public static class ProxyExtensions
{
    public static IServiceCollection AddProxyPipeline(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IProxyPipeline, DefaultProxyPipeline>();
        return services.AddMemoryCache();
    }

    public static IServiceCollection AddProxyTransport<TTransport>(this IServiceCollection services)
        where TTransport : class, IProxyTransport
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton<IProxyTransport, TTransport>();
        return services;
    }
}
