---
title: "Ifx"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# Ifx

Install `vc.Ifx` for the runtime and its integrations. Release packages include
`net10.0`, `net10.0-windows` and `net10.0-android` assets. ASP.NET Core hosting
and Kafka integration are available in the server and Windows assets. MSMQ is
available on Windows.
Use the [repository guide](../../README.md) for package versions, compiler tooling
and migration notes.

## Choose a capability

| Task | Start here |
| --- | --- |
| Define requests, outcomes and typed values | [Component and value contracts](Contracts.md) |
| Compose a predicate and execute an ordered query | [Filtering](Filtering/README.md), [Querying](Querying/README.md), [EF Core](Querying/EntityFrameworkCore/Filtering/README.md) |
| Validate input | [Validation](Validation/README.md) and [JSON rules](Validation/RulesEngine/README.md) |
| Dispatch a typed request locally or remotely | [Pipeline](Pipeline/README.md) and [gRPC](Transport/Grpc/README.md) |
| Wrap transport calls in policies | [Proxy](Proxy/README.md), [interceptor inventory](Proxy/Interceptors/README.md) and [HTTP](Proxy/Http/README.md) |
| Host endpoints or request-scoped adapters | [Web API](Hosting/AspNetCore/WebApi/README.md) and [ASP.NET Core proxies](Hosting/AspNetCore/Proxies/README.md) |
| Report unhandled managed exceptions in a .NET MAUI app | [MAUI](Hosting/Maui/README.md) |
| Read configuration and secrets | [Configuration](Configuration/ConfigurationProvider.cs), [Secrets](Secrets/README.md) and [Key Vault](Secrets/Azure/KeyVault/README.md) |
| Exchange messages | [Messaging providers](Messaging/README.md) |
| Read and write data | [Storage](Storage/README.md) and [archives](../Ifx.Archiving/README.md) |

## Register a policy

```csharp
using Microsoft.Extensions.DependencyInjection;
using vc.Ifx;
using vc.Ifx.Proxy;
using vc.Ifx.Proxy.Interceptors.Logging;

services.AddProxyPipeline();
services.AddLoggingInterceptor();
```

Register an `IProxyTransport` before resolving the scoped `IProxyPipeline`. Use `AddInterceptor<T>()` for a custom policy. Lower order values run first. Equal values preserve registration order.

## Verify changes

Run `./scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors` in PowerShell at the repository root. See [test and coverage commands](../../tests/README.md) for focused checks and coverage reports.
