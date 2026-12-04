using vc.Ifx;
using vc.Ifx.Component;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy.Exceptions;
using vc.Ifx.Querying;
using vc.Ifx.Querying.Serialization;
using vc.Ifx.Secrets;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using System.Threading.RateLimiting;

// Copyright (c) 2025 Ifx. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for license information.

namespace vc.Ifx.Proxy.Interceptors.Resilience;

/// <summary>
/// Interceptor that provides resilience capabilities using Microsoft.Extensions.Resilience and Polly.
/// </summary>
public sealed class ResilienceInterceptor(ILogger<ResilienceInterceptor> logger, ResiliencePipeline? resiliencePipeline = null) : IInterceptor
{

    private readonly ILogger<ResilienceInterceptor> logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly ResiliencePipeline resiliencePipeline = resiliencePipeline ?? CreateDefaultPipeline();

    /// <summary>
    /// Gets the execution order for this interceptor.
    /// </summary>
    public int Order => 10; // Resilience typically runs early in the pipeline

    /// Invokes the interceptor with resilience protection.
    /// <typeparam name="T">The type of the response data.</typeparam>
    /// <param name="context">The proxy context.</param>
    /// <param name="next">The next delegate in the pipeline.</param>
    /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation with the response.</returns>
    public async Task<ProxyResponse<T>> InvokeAsync<T>(ProxyContext context, ProxyDelegate<T> next, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, context.CancellationToken);
        linked.Token.ThrowIfCancellationRequested();
        string operationName = context.OperationName ?? "Unknown";
        string correlationId = context.CorrelationId ?? "Undefined";
        try
        {
            logger.LogDebug("Applying resilience pipeline for operation '{OperationName}'. Correlation ID: '{CorrelationId}'", operationName, correlationId);
            ProxyResponse<T> proxyResponse = await resiliencePipeline.ExecuteAsync(ct => new ValueTask<ProxyResponse<T>>(next(context, ct)), linked.Token).ConfigureAwait(false);
            context.Metadata["ResilienceApplied"] = "true";
            logger.LogDebug("Resilience pipeline completed successfully for operation '{OperationName}'. Correlation ID: '{CorrelationId}'", operationName, correlationId);
            return proxyResponse;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            context.Metadata["ResilienceException"] = ex.GetType().Name;
            logger.LogError(ex, "Resilience pipeline failed for operation '{OperationName}'. Correlation ID: '{CorrelationId}'", operationName, correlationId);
            throw;
        }
    }

    /// Creates a default resilience pipeline with retry and circuit breaker.
    /// <returns>A configured resilience pipeline.</returns>
    private static ResiliencePipeline CreateDefaultPipeline()
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new()
            {
                ShouldHandle = new PredicateBuilder().Handle<RetryableTransportException>(),
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true
            })
            .AddCircuitBreaker(new()
            {
                ShouldHandle = new PredicateBuilder().Handle<RetryableTransportException>(),
                FailureRatio = 0.5,
                SamplingDuration = TimeSpan.FromSeconds(30),
                MinimumThroughput = 5,
                BreakDuration = TimeSpan.FromMinutes(1)
            })
            .AddTimeout(TimeSpan.FromSeconds(30))
            .Build();
    }
}
