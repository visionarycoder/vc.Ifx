using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Maui.Hosting;
using vc.Ifx.Hosting.Maui.ExceptionHandling.Internal;

namespace vc.Ifx.Hosting.Maui.ExceptionHandling;

public static class MauiExceptionHandlingExtensions
{
    /// <summary>Installs managed exception reporting when the MAUI application is built.</summary>
    public static MauiAppBuilder UseIfxExceptionHandling(this MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IMauiInitializeService, MauiGlobalExceptionHandler>());
        return builder;
    }
}
