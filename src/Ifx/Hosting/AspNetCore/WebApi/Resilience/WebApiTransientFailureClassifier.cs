using vc.Ifx.Hosting.AspNetCore.WebApi.Responses;
using Polly.Timeout;

namespace vc.Ifx.Hosting.AspNetCore.WebApi.Resilience;

/// <summary>Conservative default exception classification for explicitly replay-safe operations.</summary>
public sealed class WebApiTransientFailureClassifier : IWebApiTransientFailureClassifier
{
    /// <inheritdoc />
    public bool IsTransient(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return exception switch
        {
            HttpRequestException { StatusCode: null } => true,
            HttpRequestException http => HttpResponseCatalog.TryGet((int)http.StatusCode!.Value, out var entry)
                && entry.Retryability == HttpRetryability.PotentiallyTransient,
            TimeoutRejectedException or TimeoutException => true,
            _ => false
        };
    }
}
