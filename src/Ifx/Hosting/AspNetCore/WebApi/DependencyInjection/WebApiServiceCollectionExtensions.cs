using vc.Ifx.Hosting.AspNetCore.WebApi.ExceptionHandling;
using vc.Ifx.Hosting.AspNetCore.WebApi.Resilience;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace vc.Ifx.Hosting.AspNetCore.WebApi.DependencyInjection;

/// <summary>Registers replaceable Web API hosting infrastructure.</summary>
public static class WebApiServiceCollectionExtensions
{
    /// <summary>Registers error handling and validated resilience options without replacing application services.</summary>
    public static IServiceCollection AddWebApi(
        this IServiceCollection services,
        Action<WebApiExceptionHandlingOptions>? configureExceptionHandling = null,
        Action<WebApiResilienceOptions>? configureResilience = null)
    {
        services.AddWebApiExceptionHandling(configureExceptionHandling);

        services.AddOptions<WebApiResilienceOptions>()
            .Configure(options => configureResilience?.Invoke(options))
            .Validate(options => { options.Validate(); return true; })
            .ValidateOnStart();

        services.TryAddSingleton<IWebApiResiliencePipelineFactory, WebApiResiliencePipelineFactory>();
        services.TryAddSingleton<IWebApiTransientFailureClassifier, WebApiTransientFailureClassifier>();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }

    /// <summary>Registers the default global exception handler and Problem Details services.</summary>
    /// <remarks>
    /// Register application exception handlers first so they can handle exceptions before the default.
    /// ASP.NET Core records diagnostics for server errors handled by the default unless the host
    /// configures its own diagnostics policy.
    /// </remarks>
    public static IServiceCollection AddWebApiExceptionHandling(
        this IServiceCollection services,
        Action<WebApiExceptionHandlingOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddProblemDetails();
        services.AddOptions<WebApiExceptionHandlingOptions>()
            .Configure(options => configure?.Invoke(options))
            .Validate(options => { options.Validate(); return true; })
            .ValidateOnStart();

        services.TryAddSingleton<IProblemDetailsExceptionMapper, ProblemDetailsExceptionMapper>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IExceptionHandler, GlobalExceptionHandler>());
        services.PostConfigure<ExceptionHandlerOptions>(options =>
            options.SuppressDiagnosticsCallback ??= GlobalExceptionHandler.SuppressDiagnostics);

        return services;
    }

    /// <summary>Adds ASP.NET Core exception handling using the registered handlers.</summary>
    /// <remarks>
    /// Built-in middleware short-circuits aborted cancellation/I/O failures with status 499
    /// before handlers run, and clears unstarted response headers before mapping other errors.
    /// Required headers for mapped errors must be supplied by trusted code after that reset.
    /// Prefer ordinary authentication challenges and routing responses when applicable.
    /// </remarks>
    public static IApplicationBuilder UseWebApiExceptionHandling(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseExceptionHandler();
    }
}
