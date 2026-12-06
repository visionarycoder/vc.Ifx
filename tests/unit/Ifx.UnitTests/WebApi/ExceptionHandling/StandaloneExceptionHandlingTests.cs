using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using vc.Ifx.Hosting.AspNetCore.WebApi.DependencyInjection;

namespace vc.Ifx.UnitTests.WebApi.ExceptionHandling;

[TestClass]
public sealed class StandaloneExceptionHandlingTests
{
    [TestMethod]
    [DataRow("/standalone-exception-test/controller")]
    [DataRow("/standalone-exception-test/minimal")]
    public async Task StandaloneHandlerReturnsSafeProblemDetailsForControllersAndMinimalEndpoints(string route)
    {
        var builder = CreateBuilder();
        builder.Services.AddControllers().AddApplicationPart(typeof(ExceptionHandlingTestController).Assembly);
        builder.Services.AddWebApiExceptionHandling();

        await using var app = builder.Build();
        app.UseWebApiExceptionHandling();
        app.MapControllers();
        app.MapGet("/standalone-exception-test/minimal", () => Fail(new InvalidOperationException("private diagnostic")));
        await app.StartAsync();

        using var client = app.GetTestClient();
        using var response = await client.GetAsync(route + "?token=private-query");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        (response.Content.Headers.ContentType?.MediaType).Should().Be("application/problem+json");
        var body = await response.Content.ReadAsStringAsync();
        body.Should().NotContain("private diagnostic").And.NotContain("private-query").And.NotContain("exceptionType");
        using var json = JsonDocument.Parse(body);
        json.RootElement.GetProperty("status").GetInt32().Should().Be(500);
        json.RootElement.GetProperty("instance").GetString().Should().Be(route);
        json.RootElement.GetProperty("traceId").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [TestMethod]
    public async Task NativeDiagnosticsReportIfxServerErrorsAndRespectPriorHandlers()
    {
        using var log = new ExceptionLog();
        var builder = CreateBuilder();
        builder.Logging.AddProvider(log);
        builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
        builder.Services.AddWebApiExceptionHandling(options => options.Map<FormatException>(401, "Unauthorized"));
        var serverError = new InvalidOperationException("server error");
        var fallbackError = new FormatException("missing challenge header");

        await using var app = builder.Build();
        app.UseWebApiExceptionHandling();
        app.MapGet("/server", () => Fail(serverError));
        app.MapGet("/client", () => Fail(new ArgumentException("mapped client error")));
        app.MapGet("/application", () => Fail(new ArithmeticException("custom application failure")));
        app.MapGet("/fallback", () => Fail(fallbackError));
        await app.StartAsync();

        using var client = app.GetTestClient();
        using var server = await client.GetAsync("/server");
        using var mapped = await client.GetAsync("/client");
        using var application = await client.GetAsync("/application");
        using var fallback = await client.GetAsync("/fallback");

        server.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        mapped.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        application.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        fallback.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        log.Exceptions.Should().Equal(serverError, fallbackError);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task ApplicationCanSuppressServerErrorDiagnostics(bool configureBeforeRegistration)
    {
        using var log = new ExceptionLog();
        var builder = CreateBuilder();
        builder.Logging.AddProvider(log);
        if (configureBeforeRegistration)
            ConfigureDiagnosticSuppression(builder.Services);
        builder.Services.AddWebApiExceptionHandling();
        if (!configureBeforeRegistration)
            ConfigureDiagnosticSuppression(builder.Services);

        await using var app = builder.Build();
        app.UseWebApiExceptionHandling();
        app.MapGet("/server", () => Fail(new InvalidOperationException("server error")));
        await app.StartAsync();

        using var client = app.GetTestClient();
        using var response = await client.GetAsync("/server");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        log.Exceptions.Should().BeEmpty();
    }

    private static WebApplicationBuilder CreateBuilder()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production, Args = [] });
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        return builder;
    }

    private static void ConfigureDiagnosticSuppression(IServiceCollection services) =>
        services.Configure<ExceptionHandlerOptions>(options => options.SuppressDiagnosticsCallback = _ => true);

    private static string Fail(Exception exception) => throw exception;

    private sealed class ApplicationExceptionHandler : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not ArithmeticException)
                return ValueTask.FromResult(false);

            httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return ValueTask.FromResult(true);
        }
    }

    private sealed class ExceptionLog : ILoggerProvider
    {
        public ConcurrentQueue<Exception> Exceptions { get; } = new();

        public ILogger CreateLogger(string categoryName) => new Recorder(categoryName, Exceptions);

        public void Dispose() { }

        private sealed class Recorder(string categoryName, ConcurrentQueue<Exception> exceptions) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) =>
                logLevel == LogLevel.Error && categoryName.StartsWith("Microsoft.AspNetCore.Diagnostics.", StringComparison.Ordinal);

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (IsEnabled(logLevel) && exception is not null)
                    exceptions.Enqueue(exception);
            }
        }
    }
}
