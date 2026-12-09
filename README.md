---
title: vc.Ifx
doc_type: readme
status: active
last_updated: 2026-12-08
---

# vc.Ifx

[![Framework quality and publish](https://github.com/visionarycoder/vc.Ifx/actions/workflows/publish.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.Ifx/actions/workflows/publish.yml)
[![MIT License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

vc.Ifx provides reusable .NET runtime components and Roslyn compiler tooling for application teams. It is a library and tooling repository; it does not contain an application host. Consumers select and reference the packages their applications require.

## Changes in 5.0.5

The shared build uses C# preview with the SDK selected in `global.json`.
QuerySpec uses the sort order when seeking floating-point cursor pages and requires
ordering for positive offsets. The packaged analyzer checks component references
and prevents direct calls to sibling Managers. The release workflow verifies all
five published package contracts and runs the trimmed Android MAUI consumer on
an emulator.

## Changes in 5.0.4

Default interceptor telemetry records the exception type and error status.
EF Core uses the 10.0.15 servicing release. The release gate compares packed
assemblies with the published 5.0.3 APIs and tests the verified runtime package
in clean ASP.NET Core and .NET MAUI consumers. See the
[packaging checks and dependency measurements](docs/packaging/README.md).

## Changes in 5.0.3

Use `AddWebApiExceptionHandling()` to register standalone ASP.NET Core Problem
Details handling. Use `UseIfxExceptionHandling()` during .NET MAUI startup to
report unhandled managed exceptions. See the [Web API](src/Ifx/Hosting/AspNetCore/WebApi/README.md)
and [MAUI](src/Ifx/Hosting/Maui/README.md) guides.

## Changes in 5.0.2

### Temporal API

Import `vc.Ifx.Temporal` for `IClock`. Use `Months.January` and the other named
catalog values for calendar months. `Months.FromName` accepts full and abbreviated
names, and `Months.FromOrdinal` looks up by number. `Month` carries the month data
and can still be restored from its ordinal in existing JSON.

Roslyn diagnostics use four-digit `VC` IDs. `VC3601` checks VBD layer
dependencies in consuming builds. Mapper generation handles name collisions
and inaccessible setters. See the [diagnostic catalog](docs/roslyn/diagnostic-catalog.md).

## Changes in 5.0.1

FilterSpec preserves CLR conversions of captured values. QuerySpec cursor pages
use the same string comparison for ordering and ties. EF projections retain
registered includes and the query's tracking mode.

## Migrating to 5.0

Declare `Order` on every custom `IInterceptor` and replace any
`OrderedInterceptor<T>` wrapper with the priority on the implementation.
The typed and proxy pipelines apply the same stable ascending order. Proxy
timing measures the complete call, including retries. Convert legacy FilterSpec
JSON before upgrading. Update imports for the
[interceptor namespace changes](src/Ifx/Proxy/Interceptors/README.md#migrating-from-4x).

## Changes in 4.2.0

Operations can opt in to auditing authorized cache hits. Release checks exercise
SQL Server query execution and restore the candidate package in a sample project.
The integration suite covers journal recovery after delivery and before confirmation.

## Changes in 4.1.0

The SQLite revision journal now supports ordered history reads and an additive evidence-aware publication confirmation. A caller can persist the independently verified destination revision alongside confirmation of the committed content digest in one transaction. Existing callers and namespaces are unchanged. See the [storage guide](src/Ifx/Storage/README.md).

## Changes in 4.0.1

All built-in interceptors now declare `Order` explicitly. Priorities and public namespaces are unchanged. The [interceptor inventory](src/Ifx/Proxy/Interceptors/README.md) covers default registration, timing, metrics and the ordering adapter. See the [runtime guide](src/Ifx/README.md) for current namespaces and provider registration. The [runtime API index](docs/component-surface.md) links public types to their source files.

## Migrating to 4.0

Version 4 changes public type identities and the storage contract. Rebuild consumers after updating the calls below.

| Previous API | Version 4 |
| --- | --- |
| Pipeline and proxy interceptor interfaces, order attribute | Implement `vc.Ifx.IInterceptor` and expose `int Order`. Register with `services.AddInterceptor<T>()`. |
| `AddAzureKeyVaultSecrets` | Import `vc.Ifx.Secrets` and call `services.AddSecrets(configuration)`. Local secrets require explicit opt-in. |
| `AddConnectionStringFromSecret` | Await `services.AddConnectionStringFromSecretAsync(provider, name, cancellationToken)` during startup. |
| `AddIfxWebApi`, `UseIfxWebApiExceptionHandling`, `AddIfxOpenTelemetry` | Use `AddWebApi`, `UseWebApiExceptionHandling`, `AddOpenTelemetry`. The three health check methods also drop the Ifx prefix. |
| Logging registration overloads | Use `AddLoggingInterceptor()`, `AddTimingInterceptor()` or `AddLoggingInterceptors(configure)` in `vc.Ifx.Proxy.Interceptors.Logging`. |
| Proxy configuration types | Import `vc.Ifx.Configuration` or `vc.Ifx.Configuration.Local`. Azure App Configuration uses `AzureConfigurationProviderOptions` in `vc.Ifx.Configuration.Azure.AppConfiguration`. |
| `Identifier<T>` | Use `Identity<T>`. Call `NewRandom()` for UUID v4 or `New()` for UUID v7. Register `IdentityJsonConverterFactory` for scalar GUID payloads. |
| `NonEmptyString` | Use `NonEmptyText` to preserve whitespace. Owner-specific `NonEmptyText<T>` trims surrounding whitespace. |
| `Querying.PageRequest`, `Querying.Serialization.FilterNode` | Use `OffsetPageRequest` and `SerializedFilterNode`. Page-number requests remain in Pagination. Cursor requests still use `CursorRequest`. |
| Blocking calls on `IStorageProvider` | Await the corresponding Async method. LocalStorageProvider retains synchronous local operations. |

Lower Order values wrap higher ones. Ties preserve registration order.
Override the typed request overload, the proxy overload or both. A policy forwards calls on paths it does not implement.
Keep authorization ahead of caching. Typed resilience runs inside timing and metrics so retries count as one logical operation.
Set `HandlesRequestResilience` on custom typed retry policies to prevent accidental duplication.

### Dependency boundaries before the package split

Keep the runtime in one assembly. Finance may depend on Numerics. Identification, Numerics,
Temporal and Text depend only on shared value contracts and the BCL, with no I/O.
Configuration and Secrets own their provider contracts. Provider folders own SDK access.
Interceptors consume these capabilities. Hosting composes providers and policies.
The architecture tests check these directions and the project hierarchy gate checks project cycles.

For storage-backed identifiers, `EntityIdentifier<TEntity,TKey>` preserves raw keys on materialization.
Use `Create` to validate application input. This preserves the existing EF and scalar JSON conventions.

## Migrating to 3.0

Keep the existing NuGet IDs and assembly references. Update C# imports and
reflection names to the `vc.Ifx` root and rebuild consumers. For example,
use `vc.Ifx.Component`, `vc.Ifx.Filtering` and `vc.Ifx.Querying`. Regenerate
mapper and endpoint code with the matching compiler packages.

| API | Namespace |
| --- | --- |
| Enumeration and primitive value contracts | `vc.Ifx` |
| Currency and Money | `vc.Ifx.Finance` |
| Percentage, Percentage<T>, Ratio and numeric constraints | `vc.Ifx.Numerics` |
| Identity, Identifier and EntityIdentifier | `vc.Ifx.Identification` |
| Month, ranges, timestamps and date extensions | `vc.Ifx.Temporal` |
| Text, codes and nonempty strings | `vc.Ifx.Text` |
| HttpUrl and PortNumber | `vc.Ifx.Networking` |
| PageNumber and PageSize | `vc.Ifx.Pagination` |
| Secret, secret providers and options | `vc.Ifx.Secrets` |
| ConnectionString and data configuration | `vc.Ifx.Configuration` |
| ResponseCode | `vc.Ifx.Component` |
| Generated mappers | `vc.Ifx.Generated.Mappers` |
| Generated endpoint registry | `vc.Ifx.Generated` |
| Generated gRPC client and messages | `vc.Ifx.Transport.Grpc.Dispatch` |

Replace imports from `vc.Ifx.Primitives`, `vc.Ifx.Extensions` and `vc.Ifx.Providers` with the owning namespaces. Collection, conversion and reflection extensions live in `vc.Ifx.Collections`, `vc.Ifx.Conversion` and `vc.Ifx.Reflection`. Use `TypeExtensions` and `LogWriter` for direct static calls. Request and correlation IDs use `vc.Ifx.Observability.Correlation`. Framework information uses `vc.Ifx.Framework`. Import authentication and caching providers from their parent capability. Regenerate enumeration code and update persisted type names.

Use `Money.Currency.Code` for the string code. Money uses the invariant text format `USD 12.34`. Migrate string currencies in JSON to a currency object with a code property. Month ordinals remain 1–12 with zero reserved for unknown.

The gRPC method path and portable filter JSON remain unchanged. VC0002 now
looks for a consumer-defined `vc.Ifx.Attributes.RefactorAttribute`.

## Agent harnesses

Every candidate must pass [instruction consistency](AGENTS.md#maintenance-baseline). CI checks the build guidance, scoped adapters and referenced Agentic skills before the framework quality and publication jobs.

| Harness | Entry point |
| --- | --- |
| Codex | [AGENTS.md](AGENTS.md) and a startup hook in [.codex/hooks.json](.codex/hooks.json) |
| Claude Code | [CLAUDE.md](CLAUDE.md) and a startup hook in [.claude/settings.json](.claude/settings.json) |
| Gemini CLI | [GEMINI.md](GEMINI.md) and a startup hook in [.gemini/settings.json](.gemini/settings.json) |
| OpenCode | [AGENTS.md](AGENTS.md), loaded natively by OpenCode |

All startup hooks direct agents to the repository's canonical guidance in [AGENTS.md](AGENTS.md) and [.agents/README.md](.agents/README.md). OpenCode reads the root `AGENTS.md` automatically. Python 3.8+ on `PATH` is required for the Codex, Claude Code, and Gemini CLI hooks.

## Packages

| Package | Purpose | Target framework |
| --- | --- | --- |
| [vc.Ifx](src/Ifx/README.md) | Runtime framework and provider integrations, including Azure and Windows MSMQ | `net10.0`; `net10.0-windows`; `net10.0-android` |
| [vc.Ifx.Roslyn.Core](src/Ifx.Roslyn.Core/README.md) | Shared compiler-tooling contracts and models | `netstandard2.0` |
| [vc.Ifx.Roslyn.Analyzers](src/Ifx.Roslyn.Analyzers/README.md) | C# static analysis | `netstandard2.0` |
| [vc.Ifx.Roslyn.CodeFixes](src/Ifx.Roslyn.CodeFixes/README.md) | IDE fixes for supported analyzer diagnostics | `netstandard2.0` |
| [vc.Ifx.Roslyn.Generators](src/Ifx.Roslyn.Generators/README.md) | C# source generation | `netstandard2.0` |

Update existing package references to the IDs above. The shared compiler contracts package is `vc.Ifx.Roslyn.Core`. Use `vc.Ifx.Roslyn.Core` and `vc.Ifx.Roslyn.Core.Diagnostics` for its source imports.

The current Ifx package and runtime development version is **0.5.1**. The assembly identity uses **0.5.1.0**, the public version with a zero revision. Rebuild consumers that move from the previous **5.0.6.0** assembly identity. Tags trigger package publication, so a version in source may be ahead of the versions available on a package feed. Use the version approved for the consuming project. See [[.agents/versioning|versioning policy]] and [Directory.Build.props](Directory.Build.props).

The `vc.Ifx` package combines the runtime and provider integrations and has a broad dependency graph. Review the [integration guides](src/Ifx/README.md) before adding it to an application.

## Consume a package

Add the package reference that matches your application. For example:

```xml
<ItemGroup>
  <PackageReference Include="vc.Ifx" Version="0.5.1" />
</ItemGroup>
```

A matching annotated release tag on `main` publishes the same validated packages
to GitHub Packages and NuGet.org. Both jobs verify the contents served by their
feed. See the [release checklist](docs/reviews/release-checklist.md) and
[packaging guide](docs/packaging/README.md).

A local build writes packages to the repository's `.nupkgs/` directory. After building the package, register the feed in the consuming solution:

```powershell
$ifxFeed = (Resolve-Path 'C:\path\to\vc.Ifx\.nupkgs').Path
dotnet nuget add source $ifxFeed --name Ifx-Local
```

The repository's [NuGet.config](NuGet.config) configures this feed for projects within the vc.Ifx checkout.

## Build and validate

The publish workflow runs the framework quality gate for pull requests and pushes to `main`. It builds and tests the solution, validates package contents and provenance, and publishes only validated packages.

Run the core local checks from PowerShell 7 with the .NET SDK selected by [global.json](global.json):

```powershell
python scripts/Test-ProjectHierarchy.py
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj -Configuration Release -WarningsAsErrors
```

See [versioning](.agents/versioning.md) for version increments. See [tests/README.md](tests/README.md) for test ownership and [onboarding](docs/onboarding/readme.md) for prerequisites and setup.

## Repository layout

| Path | Contents |
| --- | --- |
| `src/` | Packable libraries and the Roslyn reporting command-line tool |
| `tests/` | MSTest unit and integration projects and test infrastructure |
| `performance/` | BenchmarkDotNet projects |
| `docs/` | Architecture, API, onboarding, packaging, and testing guidance |
| `scripts/` | Build, validation, test, packaging, and reporting automation |
| `.agents/` | Canonical agent instructions, skills, prompts, and repository standards |
| `.github/` | GitHub Actions workflows and Copilot discovery adapters |
| `.infra/` | Reusable quality workflow implementation |
| `templates/component/` | Starting point for component contracts and services |

The [solution](vc.Ifx.slnx) groups the repository projects. Shared build settings and dependency versions are in [Directory.Build.props](Directory.Build.props), [Directory.Build.targets](Directory.Build.targets), and [Directory.Packages.props](Directory.Packages.props).

## License

Original repository material is available under the [MIT License](LICENSE). Third-party material retains its own licenses and notices.
