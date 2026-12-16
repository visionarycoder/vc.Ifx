---
title: Package validation
doc_type: readme
status: active
last_updated: 2026-12-16
---
# Package validation

Each source project declares its package identity, description, tags, repository,
and local README. The seven NuGet package IDs use the `vc.Ifx` prefix.
Archive validation checks the package ID and assembly name independently.
License and Source Link/symbol defaults are inherited from
the infrastructure-owned build configuration. Package README content remains
with the package owner; the packaging pass adds only missing mission statements.

For clean restore and publish measurements and future provider boundaries,
see [[package-footprint|Runtime package dependency footprint]].

## Instruction checks

Ifx release CI checks local build settings, scoped instructions, and harness
adapters without a sibling checkout. [Framework coordinated compatibility](https://github.com/visionarycoder/vc.Framework/blob/main/docs/smoke-testing.md#coordinated-compatibility)
verifies the external skill references against the selected Agentic revision.
Run `node scripts/tests/instructions.test.js <Agentic-checkout>` from the Ifx root
to repeat the paired check locally.

## Commands

Run from the repository root using PowerShell 7 and the .NET 10 SDK:

```powershell
pwsh -NoProfile -File scripts/packaging/Validate-Packages.ps1 -MetadataOnly

# Targeted packing, then archive validation:
./scripts/packaging/Validate-Packages.ps1 -Pack -PackageId vc.Ifx.Archiving,vc.Ifx.Archiving.SevenZip

pwsh -NoProfile -File scripts/packaging/Test-PackageValidation.ps1

# Coordinate repository-wide work before running this release check:
pwsh -NoProfile -File scripts/packaging/Validate-Packages.ps1 -Pack
```

Without `-MetadataOnly`, archives are required in `artifacts/packaging` (override
with `-PackageDirectory`). `-Pack` builds Release packages serially with
`-m:1 -p:BuildInParallel=false -p:GeneratePackageOnBuild=false`. The last property
prevents duplicate automatic packs during an explicit pack operation.
Validation fails on the first error and does not delete existing artifacts.
Use a fresh package directory for a release to avoid confusing old artifacts with
newly built packages. `-PackageId` limits source packages; all test/benchmark
packability and docs checks still run. `-SkipDocsCheck` skips only docs verification.

## Checks

- Evaluated package metadata, source README existence, MIT license, symbols, and
  Source Link settings for each selected source project.
- Actual archive README matches the source; nuspec identity, tags, description,
  license, repository URL, and commit are present.
- Stable packages do not declare prerelease public dependencies.
- Ordinary packages contain their DLL and XML documentation under their declared
  framework. Published `vc.Ifx` packages contain `net10.0`,
  `net10.0-windows` and `net10.0-android` assets. To include the Android asset
  in a local verification run, set `IfxBuildAndroid=true` before running
  `dotnet workload restore src/Ifx/Ifx.csproj --skip-manifest-update` and the
  packaging commands above.
- Ifx owns runtime and provider integrations. Roslyn packages remain separate
  compiler tooling packages. Test, benchmark, and intermediate build outputs do
  not appear in packages.
- Analyzer, generator, and code-fix assemblies live under `analyzers/dotnet/cs`,
  with private Ifx.Roslyn.Core dependencies beside them. Code fixes exclude
  Ifx.Roslyn.Analyzers. These three packages expose no runtime dependency groups or
  `lib`, `ref`, or `runtimes` assets, and do not bundle host Roslyn DLLs.
- Roslyn's ordinary library package exposes Microsoft.CodeAnalysis.Common;
  Microsoft.CodeAnalysis.Analyzers is explicitly private, preventing central
  transitive pinning from promoting a build tool into public package dependencies.
- Matching `.snupkg` archives contain portable PDBs with nonempty, commit-pinned
  Source Link document maps matching the nuspec commit. The Ifx symbols archive
  contains one PDB per target framework. These checks read PDB metadata, not just
  filenames.
- Every test/benchmark evaluates `IsPackable=false` and
  `GeneratePackageOnBuild=false`.
- Docs restore, build, and rebuild create no `obj`, `bin`, or `.no-output`
  directories. Every recursive docs item has a relative display path. The docs
  project deliberately imports no SDK build targets; clean/pack are no-ops.

The validator tests accept seven real packages and reject fourteen mutated archives.
They retain mutation fixtures under the ignored artifacts directory. These tests
do not measure framework line/branch coverage or substitute for analyzer/generator
host execution and IDE code-fix discovery tests.

## Published API baseline

The package job checks public APIs and parameter names within the major version
for every runtime target and all four Roslyn packages. It compares the staged
archives with those from the newest eligible stable tag reachable from the
candidate. The verified GitHub Packages 5.0.4 revision is the baseline for
versions without an eligible tag. The workflow verifies each archive's declared
source revision. The isolated compiler host also checks packaged diagnostic IDs,
severity, generated types, and code fixes.

When the development line is checked against the historical Ifx 5.0.1 or 5.0.4
baseline, the check suppresses only the assembly version decrease diagnostic
(`CP0003`). That decrease follows from deriving the assembly version from the
0.x public version. API and parameter name checks still apply to both comparisons.

To reproduce the comparison with the released archives already downloaded,
use the retained package directory, its manifest SHA256, and the same
source revision used to build the candidate.

```powershell
./scripts/compatibility/Test-IfxPublishedPackageCompatibility.ps1 `
    -PackageDirectory $validatedDirectory -ManifestSha256 $manifestSha256 `
    -BaselinePackageDirectory $releasedDirectory
```

## Runtime package consumers

The publish workflow restores the validated `vc.Ifx` archive in three isolated
consumers. Each consumes the exact manifest-verified archive from the quality job
through an empty NuGet package cache. The quality gate and both publication jobs
require the applicable consumers to pass. Pull requests that change only
Markdown skip these jobs.

| Consumer | Verification |
| --- | --- |
| ASP.NET Core | Publish a Release app and check Problem Details, trace ID, and redaction over an HTTP request. |
| Windows MAUI | Publish a Windows x64 app. Verify the packaged exception handler in a headless child process and after creating a native MAUI window. |
| Android MAUI | Publish a trimmed Android x64 Release APK, exercise its managed callback assembly on a desktop host, and verify startup and one redacted terminal report on an Android emulator. |

Run `scripts/packaging/Test-MauiAndroidEmulator.ps1 -Apk <path>` with an emulator
or device attached through ADB to repeat Android runtime verification. Use the
signed APK printed by the package consumer script.

To rerun a consumer against the retained validated package directory, provide
the candidate revision and manifest SHA256 from the quality job. Install the
target MAUI workload for the Windows or Android consumer.

```powershell
./scripts/packaging/Test-RuntimePackageConsumer.ps1 -Directory $validatedDirectory `
    -Revision $revision -ManifestSha256 $manifestSha256 -Consumer AspNetCore
```

## References

- [NuGet analyzer conventions](https://learn.microsoft.com/en-us/nuget/guides/analyzers-conventions)
- [Source Link in the SDK](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/8.0/source-link)
- [Shared-file requests](coordination.md)
- [Performance audit](performance-audit.md)
