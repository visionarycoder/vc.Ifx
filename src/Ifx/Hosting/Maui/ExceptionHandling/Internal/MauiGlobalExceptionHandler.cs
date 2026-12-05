using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;

namespace vc.Ifx.Hosting.Maui.ExceptionHandling.Internal;

internal sealed partial class MauiGlobalExceptionHandler(ILogger<MauiGlobalExceptionHandler> logger) : IMauiInitializeService, IDisposable
{
    private static readonly Lock registrationLock = new();
    private static MauiGlobalExceptionHandler? activeHandler;
    private bool disposed;

    void IMauiInitializeService.Initialize(IServiceProvider services)
    {
        lock (registrationLock)
        {
            if (disposed || activeHandler is not null)
                return;

            Volatile.Write(ref activeHandler, this);
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        }
    }

    public void Dispose()
    {
        lock (registrationLock)
        {
            disposed = true;
            if (!ReferenceEquals(activeHandler, this))
                return;

            Volatile.Write(ref activeHandler, null);
            AppDomain.CurrentDomain.UnhandledException -= OnUnhandledException;
            TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
        }
    }

    internal void OnUnhandledException(object? sender, UnhandledExceptionEventArgs args) =>
        Report(nameof(AppDomain), args.ExceptionObject.GetType(), args.IsTerminating);

    internal void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs args) =>
        Report(nameof(TaskScheduler), args.Exception.GetBaseException().GetType(), isTerminating: false);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "A logging provider failure must not interfere with a runtime exception notification.")]
    private void Report(string source, Type exceptionType, bool isTerminating)
    {
        if (!ReferenceEquals(Volatile.Read(ref activeHandler), this))
            return;

        try
        {
            var level = isTerminating ? LogLevel.Critical : LogLevel.Error;
            LogException(logger, level, source, exceptionType.Name, isTerminating);
        }
        catch (Exception)
        {
            // Runtime exception notifications require best-effort diagnostics.
        }
    }

    [LoggerMessage(EventId = 1, Message = "MAUI observed a managed exception from {Source} ({ExceptionType}). Process terminating: {IsTerminating}.")]
    private static partial void LogException(ILogger logger, LogLevel level, string source, string exceptionType, bool isTerminating);
}
