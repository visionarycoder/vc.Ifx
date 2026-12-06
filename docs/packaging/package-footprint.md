---
title: Runtime package dependency footprint
doc_type: report
status: active
last_updated: 2026-12-05
---

# Runtime package dependency footprint

`vc.Ifx` 5.0.3 carries the dependencies of its entire target asset. A host
that uses one calendar value still restores the providers shipped for that
target. The measured desktop publish cost is concentrated in Kafka's native
assets. The [[../architecture/root-library-consolidation|package design]] can
use that measurement to prioritize provider extraction.

## 5.0.3 measurements

These probes used a Release package rebuilt locally from revision
`e13d55210cc043638e2d29f431953c589647c6f5`, tree
`16cd1a6707c4608e90f526ef27023b4735221648`, using .NET SDK 10.0.404 on Windows.
The reconstructed archive was 1,210,421 bytes with SHA-256
`5583BCDAEAC1FDFBF090E4701A16078EC13C04FBEF73F53954A5F75EDB92E221`.
Each consumer restored into an empty cache using the local artifact and cached
dependency archives.

The two builds of each host show the same `January` text. The first uses the
literal and the second reads `Months.January.Name` from `vc.Ifx`.

| Host | Resolved packages, baseline → Ifx | Archive bytes, baseline → Ifx | Release output bytes, baseline → Ifx |
| --- | ---: | ---: | ---: |
| .NET 10 console | 0 → 83 | 0 → 104,941,019 | 16,211 → 133,970,392 |
| ASP.NET Core 10 | 0 → 64 | 0 → 100,162,149 | 27,756 → 133,972,485 |
| .NET 10 MAUI Android x64 | 113 → 183 | 143,996,234 → 194,520,785 | 14,502,903 → 22,977,527 |

The package count includes every unique NuGet archive recorded in the probe's
`project.assets.json`. Archive bytes sum the corresponding compressed `.nupkg`
files. Desktop output sums the files of a framework-dependent publish with
`UseAppHost=false` and no runtime identifier. Android output measures the signed
APK from a partial-trim Release publish with AOT compilation disabled. The
local Android probe used the .NET linker 10.0.14 from the dependency cache.

- The plain console app acquires `Microsoft.AspNetCore.App` through the Ifx
  framework reference. The web SDK already provides that shared framework.
- The desktop probes each resolve `librdkafka.redist` 2.16.0. Its archive
  contributes 43,345,224 bytes, about 41% of the console restore size.
  The native files account for 94,155,216 bytes in each desktop publish.
- The Android probe selects the Android Ifx asset. ASP.NET Core and Kafka are
  scoped to the desktop and server assets, and MSMQ is scoped to Windows.
- The Android restore adds 70 packages and 50,524,551 archive bytes, while the
  signed APK grows by 8,474,624 bytes. Publishing the Ifx probe produced
  EF Core 10.0.0 linker warning `IL2037` and completed successfully.

## Boundaries for provider extraction

| Boundary | Candidate scope | Consumer evidence |
| --- | --- | --- |
| Portable core | Value types under `Temporal` and `Numerics`, portable filter nodes, and provider-neutral contracts | A plain .NET console app should restore and publish without host shared frameworks or provider SDKs. Serialized filters and value formats retain their documented shape. |
| Hosting | ASP.NET Core middleware, Problem Details, request context, and MAUI exception registration | Host consumers opt into the adapter for their platform. Verify their shared framework, workload, and activation requirements through package references. |
| Provider integrations | EF Core translation, Redis caching, Azure and AWS storage, and messaging backends | Provider SDKs flow through the corresponding opt-in package. Kafka is the first packaging candidate by measured restore cost. Its native assets and MSMQ remain platform-scoped. |

Core contracts define the dependency direction. Host and provider adapters
reference the contracts they use. A future package move needs a compatibility
plan for existing package references and assembly-qualified type identities.
Establish the same clean consumer baselines before moving types and compare
their restore and publish outputs afterward.

## Repeat the measurement

1. Get the exact `vc.Ifx` archive from a verified release or rebuild it using
   [[./README|Package validation]]. Record the revision, SDK, artifact hash,
   target framework, runtime identifier, and publish settings.
2. Create paired console, empty ASP.NET Core, or MAUI templates outside the
   repository. Use the same SDK and app behavior in each pair. Add a
   `PackageReference` with an exact version such as `[5.0.3]` to the Ifx
   project and use `Months.January.Name` in the corresponding source.
3. Use a fresh package directory for every restore. In the probe's NuGet
   configuration, map `vc.Ifx` to the feed holding the measured archive and
   map dependencies to their configured sources. Check the restored
   `vc.ifx` archive's SHA-256 against the input.
4. Restore and publish each project with the same options. For desktop
   measurements use a framework-dependent Release build with no runtime identifier.
   For Android measurements use the Android workload and `android-x64`, partial
   trimming, AOT disabled, and `apk` format. Record the signed APK length.
5. From a probe directory, use the restore graph and the actual publish folder
   to calculate the two sizes. Repeat for the companion project with its own
   fresh package and publish directories.

```powershell
$cache = Join-Path (Get-Location) 'footprint-packages'
dotnet restore Probe.csproj --configfile NuGet.Config --packages $cache
dotnet publish Probe.csproj --no-restore -c Release -p:UseAppHost=false -o footprint-publish

$assets = Get-Content -LiteralPath 'obj/project.assets.json' -Raw | ConvertFrom-Json -AsHashtable
$packages = @($assets.libraries.Values | Where-Object type -eq 'package')
$archives = foreach ($package in $packages) {
    Get-ChildItem -LiteralPath (Join-Path $cache $package.path) -File -Filter '*.nupkg'
}
[pscustomobject]@{
    Packages = $packages.Count
    ArchiveBytes = ($archives | Measure-Object Length -Sum).Sum
    PublishBytes = (Get-ChildItem -LiteralPath 'footprint-publish' -File -Recurse | Measure-Object Length -Sum).Sum
}
```

[NuGet package source mapping](https://learn.microsoft.com/en-us/nuget/consume-packages/package-source-mapping)
