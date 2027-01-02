---
title: vc.Ifx
doc_type: readme
status: active
last_updated: 2027-01-02
---

# vc.Ifx

[![Framework quality and publish](https://github.com/visionarycoder/vc.Ifx/actions/workflows/publish.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.Ifx/actions/workflows/publish.yml)
[![MIT License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

vc.Ifx provides reusable .NET runtime components and Roslyn compiler tooling for application teams. It is a library and tooling repository; it does not contain an application host. Consumers select and reference the packages their applications require. vc.Ifx is one of the four vc.Framework component repositories: vc.Governance defines the delivery rules, vc.Agentic the agent procedures, and vc.Lingua the agent communication language.

> [!tip] Documentation
> Start with the [topic index](docs/index.md) or browse the [table of contents](docs/toc.md).

## Proposed code reuse contracts

The [technical requirements](docs/architecture/code-reuse-contracts.md) cover source normalization, intent and source embeddings, vector storage, index maintenance and similarity discovery. The [acceptance criteria](docs/testing/code-reuse-acceptance.md) specify the expected evidence. These documents describe future capabilities. The current packages do not provide these operations.

## Agent harnesses

Every candidate must pass [instruction consistency](AGENTS.md#maintenance-baseline). CI checks the build guidance, scoped adapters and referenced Agentic skills before the framework quality and publication jobs.

| Harness | Entry point |
| --- | --- |
| Codex | [AGENTS.md](AGENTS.md) and a startup hook in [.codex/hooks.json](.codex/hooks.json) |
| Claude Code | [CLAUDE.md](CLAUDE.md) and a startup hook in [.claude/settings.json](.claude/settings.json) |
| GitHub Copilot | [Copilot instructions](.github/copilot-instructions.md) and [startup hook](.github/hooks/entry.json) |
| Gemini CLI | [GEMINI.md](GEMINI.md) and a startup hook in [.gemini/settings.json](.gemini/settings.json) |
| OpenCode | [AGENTS.md](AGENTS.md), loaded natively by OpenCode |

All startup hooks direct agents to the repository's canonical guidance in [AGENTS.md](AGENTS.md) and [.agents/README.md](.agents/README.md). OpenCode reads the root `AGENTS.md` automatically. Python 3.8+ on `PATH` is required for the four startup hooks. GitHub Copilot uses `python3` on Unix.

## Packages

| Package | Purpose | Target framework |
| --- | --- | --- |
| [vc.Ifx](src/Ifx/README.md) | Runtime framework and provider integrations, including Azure and Windows MSMQ | `net10.0`; `net10.0-windows`; `net10.0-android` |
| [vc.Ifx.Archiving](src/Ifx.Archiving/README.md) | Archive contracts, ZIP, TAR, and GZip | `net10.0` |
| [vc.Ifx.Archiving.SevenZip](src/Ifx.Archiving.SevenZip/README.md) | 7-Zip provider | `net10.0` |
| [vc.Ifx.Roslyn.Core](src/Ifx.Roslyn.Core/README.md) | Shared compiler-tooling contracts and models | `netstandard2.0` |
| [vc.Ifx.Roslyn.Analyzers](src/Ifx.Roslyn.Analyzers/README.md) | C# static analysis | `netstandard2.0` |
| [vc.Ifx.Roslyn.CodeFixes](src/Ifx.Roslyn.CodeFixes/README.md) | IDE fixes for supported analyzer diagnostics | `netstandard2.0` |
| [vc.Ifx.Roslyn.Generators](src/Ifx.Roslyn.Generators/README.md) | C# source generation | `netstandard2.0` |

Update existing package references to the IDs above. The shared compiler contracts package is `vc.Ifx.Roslyn.Core`. Use `vc.Ifx.Roslyn.Core` and `vc.Ifx.Roslyn.Core.Diagnostics` for its source imports.

The current Ifx package and runtime development version is **0.7.1**. The assembly identity derives from the public version as **0.7.1.0**. Rebuild consumers when moving from the previous assembly identity. See the [versioning policy](.agents/versioning.md) and [Directory.Build.props](Directory.Build.props).

**Breaking change in 0.7.0.** `ComponentResponse<T>` is now abstract. Define a concrete response in the provider contract and call the protected base constructor. Replace direct construction before rebuilding. See the [component contracts](src/Ifx/Contracts.md).

The `vc.Ifx` package combines the runtime and provider integrations and has a broad dependency graph. Review the [integration guides](src/Ifx/README.md) before adding it to an application.

## Consume a package

Add the package reference that matches your application. For example:

```xml
<ItemGroup>
  <PackageReference Include="vc.Ifx" Version="0.7.1" />
</ItemGroup>
```

A matching annotated release tag on `main` publishes the same validated packages
to GitHub Packages and NuGet.org. Both jobs verify the contents served by their
feed. See the [release checklist](docs/reviews/release-checklist.md) and
[packaging guide](docs/packaging/README.md).

For archive-only applications, reference `vc.Ifx.Archiving` for ZIP, TAR, and GZip. Reference
`vc.Ifx.Archiving.SevenZip` to add 7-Zip support. The full `vc.Ifx` package keeps its existing
archive namespaces and registration methods and forwards the public archive types to their owning assemblies.
See [ADR-0008](docs/adr/adr-0008.md) for the assembly identity details.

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
