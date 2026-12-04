using vc.Ifx;
using vc.Ifx.Component;
using vc.Ifx.Pipeline;
using vc.Ifx.Proxy.Exceptions;
using vc.Ifx.Querying;
using vc.Ifx.Querying.Serialization;
using vc.Ifx.Providers.Secrets;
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

namespace vc.Ifx.Proxy.Interceptors.Resilience;

/// <summary>
/// Rate limiter configuration for tracking request counts and time windows.
/// </summary>
public sealed class RateLimiterConfig
{
    /// <summary>
    /// Gets or sets the maximum number of requests allowed in the time window.
    /// </summary>
    public int MaxRequests { get; set; } = 100;
    /// Gets or sets the time window for rate limiting.
    public TimeSpan TimeWindow { get; set; } = TimeSpan.FromMinutes(1);
}
