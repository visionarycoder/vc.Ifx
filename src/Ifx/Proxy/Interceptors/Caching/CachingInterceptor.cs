using vc.Ifx.Caching;

// Copyright (c) 2025 Ifx. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for license information.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace vc.Ifx.Proxy.Interceptors.Caching;

/// <summary>
/// Interceptor that provides intelligent caching for proxy operations to improve performance.
/// Uses configurable cache policies and providers for flexible caching strategies.
/// </summary>
public sealed class CachingInterceptor : IInterceptor
{
    private sealed class DelegateCacheKeyProvider(Func<ProxyContext, string> keyGenerator) : ICacheKeyProvider
    {
        public string? GenerateKey(ProxyContext context) => keyGenerator(context);
    }

    /// <inheritdoc />
    public int Order => 50;

    private readonly ILogger<CachingInterceptor> logger;
    private readonly IProxyCache proxyCache;
    private readonly ICacheKeyProvider keyProvider;
    private readonly ICachePolicyProvider policyProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="CachingInterceptor"/> class.
    /// </summary>
    public CachingInterceptor(
        ILogger<CachingInterceptor> logger,
        IProxyCache proxyCache,
        ICacheKeyProvider keyProvider,
        ICachePolicyProvider policyProvider)
    {
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this.proxyCache = proxyCache ?? throw new ArgumentNullException(nameof(proxyCache));
        this.keyProvider = keyProvider ?? throw new ArgumentNullException(nameof(keyProvider));
        this.policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
    }

    /// <summary>
    /// Backward-compatible constructor that adapts IMemoryCache and options into provider-based caching services.
    /// </summary>
    public CachingInterceptor(
        ILogger<CachingInterceptor> logger,
        IMemoryCache cache,
        CachingOptions options)
        : this(
            logger,
            new MemoryProxyCache(cache ?? throw new ArgumentNullException(nameof(cache))),
            CreateKeyProvider(options),
            new DefaultCachePolicyProvider(options))
    {
    }

    /// <summary>
    /// Invokes the caching interceptor logic for proxy operations.
    /// Attempts cache retrieval before execution and caches successful responses.
    /// </summary>
    public async Task<ProxyResponse<T>> InvokeAsync<T>(ProxyContext context, ProxyDelegate<T> next, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        cancellationToken.ThrowIfCancellationRequested();
        string operationName = context.OperationName ?? "Unknown";
        string correlationId = context.CorrelationId ?? "None";

        if (IsCachingDisabled(context))
        {
            logger.LogDebug("Caching disabled for operation '{OperationName}'. Correlation ID: '{CorrelationId}'",
                operationName, correlationId);
            return await next(context, cancellationToken).ConfigureAwait(false);
        }

        CachePolicy cachePolicy = policyProvider.GetPolicy(context);
        if (!cachePolicy.IsCachingEnabled || !policyProvider.ShouldCache(context))
        {
            logger.LogDebug("Caching policy disabled for operation '{OperationName}'. Correlation ID: '{CorrelationId}'",
                operationName, correlationId);
            return await next(context, cancellationToken).ConfigureAwait(false);
        }

        string? cacheKey = keyProvider.GenerateKey(context);
        if (string.IsNullOrWhiteSpace(cacheKey))
        {
            logger.LogDebug("Cache key generation bypassed caching for operation '{OperationName}'. Correlation ID: '{CorrelationId}'",
                operationName, correlationId);
            return await next(context, cancellationToken).ConfigureAwait(false);
        }

        var entry = await CacheAside.GetOrCreateAsync(LookupAsync(), token => next(context, token),
            StoreAsync, cancellationToken).ConfigureAwait(false);
        context.Metadata["CacheHit"] = entry.Hit;
        context.Metadata["CacheKey"] = cacheKey;
        logger.LogDebug("Cache lookup for {OperationName} completed. Hit: {CacheHit}. Correlation ID: {CorrelationId}",
            operationName, entry.Hit, correlationId);
        return entry.Value;

        async Task<(bool Hit, ProxyResponse<T> Value)> LookupAsync()
        {
            var response = await proxyCache.GetAsync<T>(cacheKey, cancellationToken).ConfigureAwait(false);
            return (response is not null, response!);
        }

        Task StoreAsync(ProxyResponse<T> response, CancellationToken token)
        {
            if (!ShouldCacheResponse(response, cachePolicy)) return Task.CompletedTask;
            var expiration = GetExpiration(context, cachePolicy);
            return expiration > TimeSpan.Zero
                ? proxyCache.SetAsync(cacheKey, response, expiration, token)
                : Task.CompletedTask;
        }
    }

    private static ICacheKeyProvider CreateKeyProvider(CachingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options.KeyGenerator is null
            ? new DefaultCacheKeyProvider()
            : new DelegateCacheKeyProvider(options.KeyGenerator);
    }

    private static TimeSpan GetExpiration(ProxyContext context, CachePolicy cachePolicy)
    {
        if (context.Metadata.TryGetValue("CacheDurationSeconds", out object? durationObj) &&
            durationObj is int seconds &&
            seconds > 0)
        {
            return TimeSpan.FromSeconds(seconds);
        }

        return cachePolicy.Duration;
    }

    private static bool IsCachingDisabled(ProxyContext context)
    {
        if (context.Metadata.TryGetValue("DisableCache", out object? disableCache) &&
            disableCache is bool and true)
        {
            return true;
        }

        return (context.Headers ?? [])
            .Where(header => header.Key.Equals("Cache-Control", StringComparison.OrdinalIgnoreCase))
            .SelectMany(header => (header.Value ?? string.Empty).Split(','))
            .Select(directive => directive.Split('=', 2)[0].Trim())
            .Any(directive => directive.Equals("no-cache", StringComparison.OrdinalIgnoreCase) ||
                directive.Equals("no-store", StringComparison.OrdinalIgnoreCase));
    }

    private static bool ShouldCacheResponse<T>(ProxyResponse<T> response, CachePolicy policy)
    {
        if (!response.IsSuccess)
        {
            return false;
        }

        return response.Data == null || policy.ShouldCache(response.Data);
    }
}
