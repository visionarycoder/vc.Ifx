using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using vc.Ifx.Logging;
using vc.Ifx.Proxy.Interceptors.Observability;

namespace vc.Ifx.Proxy.Interceptors.Logging;

public static class LoggingInterceptorExtensions
{
    public static IServiceCollection AddLoggingInterceptor(this IServiceCollection services)
        => services.AddLoggingInterceptor<LoggingInterceptor>();

    public static IServiceCollection AddLoggingInterceptor<T>(this IServiceCollection services) where T : class, IInterceptor
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.AddLogging().AddInterceptor<T>(ServiceLifetime.Singleton);
    }

    public static IServiceCollection AddTimingInterceptor(this IServiceCollection services,
        long slowThresholdMs = 1000, long criticalThresholdMs = 5000)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddLogging();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IInterceptor, TimingInterceptor>(provider =>
            new TimingInterceptor(provider.GetRequiredService<ILogger<TimingInterceptor>>())
            {
                SlowOperationThresholdMs = slowThresholdMs,
                CriticalOperationThresholdMs = criticalThresholdMs
            }));
        return services;
    }

    public static IServiceCollection AddLoggingInterceptors(this IServiceCollection services, Action<LoggingOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        var options = new LoggingOptions();
        configure(options);
        if (options.EnableStandardLogging)
            services.AddLoggingInterceptor();
        if (options.EnableTiming)
            services.AddTimingInterceptor(options.SlowOperationThresholdMs, options.CriticalOperationThresholdMs);
        return services;
    }
}
