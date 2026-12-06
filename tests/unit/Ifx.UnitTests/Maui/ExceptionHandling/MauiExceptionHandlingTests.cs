using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;
using vc.Ifx.Hosting.Maui.ExceptionHandling;
using vc.Ifx.Hosting.Maui.ExceptionHandling.Internal;

namespace vc.Ifx.UnitTests.Maui.ExceptionHandling;

[TestClass]
[DoNotParallelize]
public sealed class MauiExceptionHandlingTests
{
    [TestMethod]
    public void MauiBuilderInitializesOneProcessReporterAndDisposalAllowsTheNextAppToReport()
    {
        var firstLog = new ExceptionLog();
        var competingLog = new ExceptionLog();
        var nextLog = new ExceptionLog();
        var builder = CreateBuilder(firstLog);
        builder.UseIfxExceptionHandling().Should().BeSameAs(builder);

        var notice = new UnhandledExceptionEventArgs(new ProbeException(), isTerminating: true);
        MauiGlobalExceptionHandler first;
        IServiceProvider firstServices;
        using (var firstApp = builder.Build())
        {
            using var competingApp = CreateBuilder(competingLog).Build();
            first = GetHandler(firstApp);
            var competing = GetHandler(competingApp);
            firstServices = firstApp.Services;
            ((IMauiInitializeService)first).Initialize(firstServices);

            first.OnUnhandledException(null, notice);
            competing.OnUnhandledException(null, notice);
            firstLog.ProbeEntries.Should().ContainSingle();
            competingLog.ProbeEntries.Should().BeEmpty();
        }

        ((IMauiInitializeService)first).Initialize(firstServices);
        first.OnUnhandledException(null, notice);
        firstLog.ProbeEntries.Should().ContainSingle();

        using var nextApp = CreateBuilder(nextLog).Build();
        GetHandler(nextApp).OnUnhandledException(null, notice);
        nextLog.ProbeEntries.Should().ContainSingle();
    }

    [TestMethod]
    [DataRow(true, LogLevel.Critical)]
    [DataRow(false, LogLevel.Error)]
    public void AppDomainNotificationReportsSeverityAndTypeWithSafeFields(bool isTerminating, LogLevel expectedLevel)
    {
        var log = new ExceptionLog();
        using var app = CreateBuilder(log).Build();

        GetHandler(app).OnUnhandledException(AppDomain.CurrentDomain,
            new UnhandledExceptionEventArgs(new ProbeException(), isTerminating));

        var entry = log.ProbeEntries.Should().ContainSingle().Which;
        AssertEntry(entry, expectedLevel, "AppDomain", isTerminating);
    }

    [TestMethod]
    public void UnobservedTaskNotificationReportsBaseExceptionAndLeavesItUnobserved()
    {
        var log = new ExceptionLog();
        using var app = CreateBuilder(log).Build();
        var notice = new UnobservedTaskExceptionEventArgs(new AggregateException(new ProbeException()));

        GetHandler(app).OnUnobservedTaskException(TaskScheduler.Default, notice);

        var entry = log.ProbeEntries.Should().ContainSingle().Which;
        AssertEntry(entry, LogLevel.Error, "TaskScheduler", isTerminating: false);
        notice.Observed.Should().BeFalse();
    }

    [TestMethod]
    public void LoggingFailureDoesNotEscapeRuntimeNotification()
    {
        var log = new ExceptionLog { ThrowOnProbe = true };
        using var app = CreateBuilder(log).Build();
        var notice = new UnobservedTaskExceptionEventArgs(new AggregateException(new ProbeException()));

        GetHandler(app).OnUnobservedTaskException(TaskScheduler.Default, notice);

        log.ProbeEntries.Should().ContainSingle();
        notice.Observed.Should().BeFalse();
    }

    [TestMethod]
    public void RegistrationRejectsNullBuilder()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => MauiExceptionHandlingExtensions.UseIfxExceptionHandling(null!));
    }

    private static MauiAppBuilder CreateBuilder(ExceptionLog log)
    {
        var builder = MauiApp.CreateBuilder(useDefaults: false);
        builder.Services.AddSingleton<ILogger<MauiGlobalExceptionHandler>>(log);
        return builder.UseIfxExceptionHandling();
    }

    private static MauiGlobalExceptionHandler GetHandler(MauiApp app) =>
        app.Services.GetServices<IMauiInitializeService>().OfType<MauiGlobalExceptionHandler>().Single();

    private static void AssertEntry(LogEntry entry, LogLevel level, string source, bool isTerminating)
    {
        entry.Level.Should().Be(level);
        entry.Fields["Source"].Should().Be(source);
        entry.Fields["ExceptionType"].Should().Be(nameof(ProbeException));
        entry.Fields["IsTerminating"].Should().Be(isTerminating);
        entry.Exception.Should().BeNull();
        entry.Message.Should().NotContain(ProbeException.PrivateMessage);
    }

    private sealed class ProbeException() : Exception(ProbeException.PrivateMessage)
    {
        public const string PrivateMessage = "private failure message";
    }

    private sealed record LogEntry(LogLevel Level, Exception? Exception, string Message, IReadOnlyDictionary<string, object?> Fields);

    private sealed class ExceptionLog : ILogger<MauiGlobalExceptionHandler>
    {
        public ConcurrentQueue<LogEntry> ProbeEntries { get; } = new();
        public bool ThrowOnProbe { get; init; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var fields = ((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary();
            if (!Equals(fields["ExceptionType"], nameof(ProbeException)))
                return;

            ProbeEntries.Enqueue(new LogEntry(logLevel, exception, formatter(state, exception), fields));
            if (ThrowOnProbe)
                throw new InvalidOperationException("test logging provider failure");
        }
    }
}
