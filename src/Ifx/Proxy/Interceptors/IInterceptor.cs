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

namespace vc.Ifx.Proxy.Interceptors;

/// <summary>
/// Base interface for all proxy interceptors.
/// </summary>
public interface IInterceptor : vc.Ifx.Pipeline.IInterceptor
{
    /// <summary>
    /// Gets the order in which this interceptor should be executed.
    /// Lower numbers execute first.
    /// </summary>
    int Order { get; }
}