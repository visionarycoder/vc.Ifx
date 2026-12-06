---
title: Ifx .NET MAUI Hosting
doc_type: readme
status: active
last_updated: 2026-12-04
---

# .NET MAUI exception reporting

The `vc.Ifx` release package provides managed exception reporting for .NET 10
MAUI apps targeting Windows or Android. A local package build includes the
Android asset when built with `IfxBuildAndroid=true` and the Android workload
installed. The package workflow installs the trimmed Android release probe on an
emulator and checks startup and exception reporting. See the
[[../../../../docs/packaging/README|packaging guide]].

In `MauiProgram.CreateMauiApp()`, register the managed exception reporter before
building the app. Configure an application logging provider to collect the
reports you need in production.

```csharp
using Microsoft.Maui.Hosting;
using vc.Ifx.Hosting.Maui.ExceptionHandling;

var builder = MauiApp.CreateBuilder();
builder.UseMauiApp<App>();
builder.UseIfxExceptionHandling();
return builder.Build();
```

The reporter subscribes to `AppDomain.UnhandledException` and
`TaskScheduler.UnobservedTaskException` during MAUI startup. It records the
notification source, exception type and process termination state through
`ILogger`. It reports process-terminating failures at Critical and other
notifications at Error. Logs contain no exception messages or stack traces.
One active app owns the process-wide subscriptions, which are removed when
its services are disposed.

The runtime retains its normal exception behavior, including process
termination. The unobserved-task event depends on garbage collection. Use
platform crash reporting for exceptions that bypass the managed hooks.
[Unhandled exceptions](https://learn.microsoft.com/en-us/dotnet/api/system.appdomain.unhandledexception?view=net-10.0)

## Application practices

- Await asynchronous UI work and handle recoverable failures in the page or
  view-model command. Use cancellable commands and cancel page or window work
  when the corresponding UI stops. [Async commands](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/asyncrelaycommand)
  [App lifecycle](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/app-lifecycle?view=net-maui-10.0)
- Dispatch UI changes to the main thread. Keep terminal reporting independent of
  the UI and use a logging provider that can accept a best-effort notification
  without waiting for the network. [Main thread](https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/appmodel/main-thread?view=net-maui-10.0)
- Use secure storage for tokens and apply the application's data minimization
  policy to crash reports and telemetry. [Secure storage](https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/storage/secure-storage?view=net-maui-10.0)
- Use a typed HTTP client with explicit timeouts and caller cancellation. Keep
  automatic retries limited to operations that can safely run again.
  [HTTP resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience)
- Verify exception reporting on each supported platform in release builds with
  the same trimming or AOT settings used for distribution.
  [MAUI trimming](https://learn.microsoft.com/en-us/dotnet/maui/deployment/trimming?view=net-maui-10.0)
