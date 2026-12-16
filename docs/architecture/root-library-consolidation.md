---
title: Ifx Project Ownership and Reusable Slices
doc_type: reference
status: active
last_updated: 2026-12-16
---

# Ifx Project Ownership and Reusable Slices

The repository now consolidates general, Azure, and Windows integrations into
the `Ifx` project, assembly, and package. This supersedes the earlier guidance
that assigned those provider families to separate projects and package IDs.

## Infrastructure scope

Ifx supplies reusable technical capabilities. Each capability owns its
technical contracts, configuration and implementation. Examples include message
transport, storage, logging, clock access and generic response envelopes. The
capability must remain usable independently of any application's vocabulary,
business rules and workflow.

Application business interfaces, commands, events, request and response
payloads, entities and value objects belong to the component that defines their
meaning and invariants. This applies to both the universal library and
suite-local Ifx. Publish supported boundary types through the owning component's
contract, keep internal objects inside the component and use the suite's
approved dependency and call paths. A message bus owns the delivery mechanism.
The publishing component owns the meaning and schema of its business event.

Reject an Ifx extraction that introduces an application's business semantics
or couples independent business volatilities. Shared consumers, matching
fields and duplicate code are insufficient grounds for extraction. Review
application ownership and proposed placement against the suite's adopted
Governance rules before relying on the shared capability.

### Generic mechanisms and provider APIs

A generic mechanism belongs in Ifx when its operations, constraints, defaults
and invariants have technical meaning independent of the application. A
bounded buffer can enforce capacity and ordering for any item type. An
interface that invokes a component's business operation belongs to that
component's contract, even if all payload types are generic and the interface
contains no implementation. Review what the API promises and which changes
would alter that promise. Type names, namespace names and generic parameters
alone cannot establish ownership.

A technical provider interface defines how callers use a mechanism such as
telemetry or storage. A no-op implementation can be a default where the
contract explicitly permits that behavior. An operational implementation
performs the capability and must be supplied when the application requires
its effects. The published Ifx package includes general-purpose operational
integrations. Assign suite-local provider implementations according to the
suite's adopted governance and the component that owns the responsibility
or resource.

### Published Ifx and suite-local Ifx

Use the published package, or an approved source checkout, when the upstream
capability meets the need. The Framework lock identifies the upstream source
revision. Record the package or source artifact actually used with the
suite's approved dependency evidence. Keep suite-local Ifx additions focused
on reusable technical needs that the upstream library does not cover, and
record their scope and owner in the suite's design. Reference the approved
upstream dependency and keep its source in the upstream checkout.

## Production packages

| Project and package | Target | Responsibility |
| --- | --- | --- |
| Ifx | net10.0; net10.0-windows; net10.0-android | Runtime, general integrations, Azure integrations, and Windows MSMQ |
| Ifx.Archiving | net10.0 | Archive contracts, ZIP, TAR, and GZip |
| Ifx.Archiving.SevenZip | net10.0 | 7-Zip provider and SharpCompress dependency |
| Ifx.Roslyn.Core | netstandard2.0 | Shared compiler contracts and architecture models |
| Ifx.Roslyn.Analyzers | netstandard2.0 | Compiler diagnostics |
| Ifx.Roslyn.Generators | netstandard2.0 | Source generation |
| Ifx.Roslyn.CodeFixes | netstandard2.0 | Workspace-based IDE code fixes |

The executable `src/Ifx.Roslyn.Reporting/Ifx.Roslyn.Reporting.csproj` targets
net10.0 and owns report-file I/O, command-line execution, and source metrics. It
is not a package.

Consolidated provider files live under [[../../src/Ifx/README|src/Ifx]] in the capability
they implement. The SDK includes C# files directly from that project tree.
EF Core lives in `Querying/EntityFrameworkCore`, gRPC in `Transport/Grpc`,
and Azure providers in `Configuration`, `Messaging`, `Secrets` and `Storage`.
MSMQ lives in `Messaging/Msmq`. The `net10.0-windows` target alone
includes MSMQ source and the `Experimental.System.Messaging` dependency. The
cross-platform `net10.0` target omits both.

See the [runtime API index](../component-surface.md) for type ownership and the [interceptor inventory](../../src/Ifx/Proxy/Interceptors/README.md) for ordering and proposed namespace changes in a future major release.

## Dependency and slice policy

The unified `Ifx` package includes the general integration and Azure provider
dependencies, plus the ASP.NET Core framework reference. This gives consumers of
the package a larger dependency graph than the former provider-specific packages.
Windows messaging remains isolated to the Windows target.

The archive packages own their code and tests. The full package references both
archive packages and forwards the existing public archive types. See
[ADR-0008](../adr/adr-0008.md) for the dependency graph and reflection compatibility.

The other consolidated source groups define capability boundaries within `Ifx`.
A later slice project should own its contracts, provider dependencies, and tests,
and should be extracted only when the reusable boundary and dependency contract
are explicit. Roslyn projects stay independent: compiler tooling does not enter
the runtime package, and netstandard compiler projects do not reference the
net10 runtime.

The core project compiles the marker attributes from
`src/Ifx.Roslyn.Generators/Attributes` and excludes that source from the
generator assembly to avoid duplicate public definitions. Reporting owns
physical report I/O. No integration source group may add a project reference
back to Ifx.

## Package migration

See [versioning](../../.agents/versioning.md) for the current package version. Use the `Ifx` package for code that
previously referenced `Ifx.Integrations`, `Ifx.Integrations.Azure`, or
`Ifx.Integrations.Windows`. Remove those three package references and rebuild
consumers. Check imports against the provider source and update assembly-qualified
type names or reflection configuration that names an old assembly. Roslyn tooling
package IDs remain separate.

## Retained data boundaries

FilterSpec remains the serializable predicate contract for component boundaries.
QuerySpec composes data-access queries for provider translation. Executable
expression trees and `IQueryable` values do not cross those boundaries.
`vc.Ifx.Filtering` owns predicate composition and portable filter nodes;
`vc.Ifx.Querying.EntityFrameworkCore` supplies EF execution extensions.

## Validation

Run `python scripts/Test-ProjectHierarchy.py` to check the solution inventory,
project references, upward dependency rules, cycles, target framework policy,
and platform-specific MSMQ dependency placement. Run builds and tests through
`scripts/Invoke-FrameworkTests.ps1`.

The package quality workflow validates all seven package and symbol pairs,
solution tests, package mutation and consumer checks, release-tag versions, and
the exact artifact inventory and hashes.
