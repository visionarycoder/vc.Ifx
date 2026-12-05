using vc.Ifx.Proxy;
// Copyright (c) 2025 Ifx. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for license information.

using System.Diagnostics;
using vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors.Security.Web;
using vc.Ifx.Proxy.Interceptors.Auditing;
using vc.Ifx.Proxy.Interceptors.Caching;
using vc.Ifx.Proxy.Interceptors.Correlation;
using vc.Ifx.Proxy.Interceptors.Logging;
using vc.Ifx.Proxy.Interceptors.Resilience;
using vc.Ifx.Proxy.Interceptors.Retries;
using vc.Ifx.Proxy.Interceptors.Security;
using vc.Ifx.Proxy.Interceptors.Telemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace vc.Ifx.Hosting.AspNetCore.Proxies.Interceptors;

/// <summary>
/// Extension methods for configuring proxy interceptors in the dependency injection container.
/// </summary>
public static class ProxyInterceptorExtensions
{
    /// <summary>
    /// Adds all proxy interceptors with their default configurations and proper ordering.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">Optional configuration action for proxy options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddProxyInterceptors(
        this IServiceCollection services,
        Action<ProxyOptions>? configureOptions = null)
    {
        Infrastructure(services);
        // Configure options
        if (configureOptions != null)
        {
            services.Configure(configureOptions);
        }
        else
            services.Configure<ProxyOptions>(options =>
            {
                // Set default values
                options.Timeout = TimeSpan.FromSeconds(30);
                options.CircuitBreakerFailures = 3;
                options.CircuitBreakerDuration = TimeSpan.FromMinutes(1);
                options.MaxRetries = 3;
                options.RetryDelay = TimeSpan.FromMilliseconds(500);
            });
        return services
            .AddSecurityInterceptor()
            .AddTelemetryInterceptor()
            .AddCorrelationInterceptor()
            .AddLoggingInterceptor()
            .AddCachingInterceptor()
            .AddResilienceInterceptor()
            .AddAuditingInterceptor();
    }

    /// Adds the security interceptor (order -200).
    public static IServiceCollection AddSecurityInterceptor(this IServiceCollection services)
    {
        Infrastructure(services);
        services.AddInterceptor<SecurityInterceptor>();
        return services;
    }

    /// Adds security enrichers and authorization policies.
    public static IServiceCollection AddSecurityEnricher<TEnricher>(this IServiceCollection services)
        where TEnricher : class, IProxySecurityEnricher
    {
        Infrastructure(services);
        services.TryAddEnumerable(ServiceDescriptor.Transient<IProxySecurityEnricher, TEnricher>());
        return services;
    }

    /// Adds an authorization policy.
    public static IServiceCollection AddAuthorizationPolicy<TPolicy>(this IServiceCollection services)
        where TPolicy : class, IProxyAuthorizationPolicy
    {
        Infrastructure(services);
        services.TryAddEnumerable(ServiceDescriptor.Transient<IProxyAuthorizationPolicy, TPolicy>());
        return services;
    }

    /// Adds JWT Bearer enricher with a token provider.
    public static IServiceCollection AddJwtBearerEnricher(
        this IServiceCollection services,
        Func<IServiceProvider, Task<string?>> tokenProvider)
    {
        Infrastructure(services);
        ArgumentNullException.ThrowIfNull(tokenProvider);
        if (services.Any(descriptor => descriptor.ServiceType == typeof(JwtBearerEnricher)))
            return services;
        services.TryAddScoped<JwtBearerEnricher>(provider =>
        {
            ILogger<JwtBearerEnricher> logger = provider.GetRequiredService<ILogger<JwtBearerEnricher>>();
            return new JwtBearerEnricher(logger, () => tokenProvider(provider));
        });
        services.AddScoped<IProxySecurityEnricher>(provider => provider.GetRequiredService<JwtBearerEnricher>());
        return services;
    }

    /// Adds the telemetry interceptor with its core-defined order.
    public static IServiceCollection AddTelemetryInterceptor(this IServiceCollection services)
    {
        services.TryAddSingleton(provider => new ActivitySource("Ifx.Proxy"));
        Infrastructure(services);
        services.AddInterceptor<TelemetryInterceptor>();
        return services;
    }

    /// Adds the correlation interceptor with its core-defined order.
    public static IServiceCollection AddCorrelationInterceptor(this IServiceCollection services)
    {
        services.TryAddSingleton<ICorrelationContext, DefaultCorrelationContext>();
        services.TryAddSingleton<ICorrelationIdGenerator, GuidCorrelationIdGenerator>();
        Infrastructure(services);
        services.AddInterceptor<CorrelationInterceptor>();
        return services;
    }

    /// Adds the logging interceptor with its core-defined order.
    public static IServiceCollection AddLoggingInterceptor(this IServiceCollection services)
    {
        Infrastructure(services);
        services.AddInterceptor<LoggingInterceptor>();
        return services;
    }

    /// Adds the caching interceptor with its core-defined order.
    public static IServiceCollection AddCachingInterceptor(this IServiceCollection services)
    {
        Infrastructure(services);
        services.TryAddSingleton<IProxyCache, NullProxyCache>();
        services.TryAddSingleton<ICacheKeyProvider, NullCacheKeyProvider>();
        services.TryAddSingleton<ICachePolicyProvider, NullCachePolicyProvider>();
        services.TryAddTransient(provider => new CachingInterceptor(
            provider.GetRequiredService<ILogger<CachingInterceptor>>(), provider.GetRequiredService<IProxyCache>(),
            provider.GetRequiredService<ICacheKeyProvider>(), provider.GetRequiredService<ICachePolicyProvider>()));
        services.AddInterceptor<CachingInterceptor>();
        return services;
    }

    /// Adds a proxy cache implementation.
    public static IServiceCollection AddProxyCache<TCache>(this IServiceCollection services)
        where TCache : class, IProxyCache
    {
        Infrastructure(services);
        services.TryAddSingleton<IProxyCache, TCache>();
        return services;
    }

    /// Adds the resilience interceptor with its core-defined order.
    public static IServiceCollection AddResilienceInterceptor(this IServiceCollection services)
    {
        Infrastructure(services);
        services.AddInterceptor<ResilienceInterceptor>();
        return services;
    }

    /// Adds the retry interceptor with its core-defined order.
    public static IServiceCollection AddRetryInterceptor(this IServiceCollection services)
    {
        Infrastructure(services);
        services.AddInterceptor<RetryInterceptor>();
        return services;
    }

    /// Adds the auditing interceptor with its core-defined order.
    public static IServiceCollection AddAuditingInterceptor(this IServiceCollection services)
    {
        services.TryAddTransient<IAuditSink, LoggingAuditSink>();
        Infrastructure(services);
        services.AddInterceptor<AuditingInterceptor>();
        return services;
    }

    /// Registers auditing before caching for operations that set ProxyContext.AuditCacheHits.
    public static IServiceCollection AddCacheHitAuditing(this IServiceCollection services)
    {
        services.AddAuditingInterceptor();
        services.TryAddTransient<AuditingInterceptor>();
        return services.AddInterceptor<CacheHitAuditingInterceptor>();
    }

    /// Adds an audit sink.
    public static IServiceCollection AddAuditSink<TSink>(this IServiceCollection services)
        where TSink : class, IAuditSink
    {
        Infrastructure(services);
        services.TryAddEnumerable(ServiceDescriptor.Transient<IAuditSink, TSink>());
        return services;
    }

    private static void Infrastructure(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddLogging();
        services.AddOptions<ProxyOptions>();
    }
}
