# vc.Ifx

**Build status:** [![Framework quality and publish](https://github.com/visionarycoder/vc.Ifx/actions/workflows/publish.yml/badge.svg?branch=main)](https://github.com/visionarycoder/vc.Ifx/actions/workflows/publish.yml) · [MIT License](LICENSE)

vc.Ifx provides reusable .NET runtime components and Roslyn compiler tooling for consuming applications. It contains no application host. Consumers add the NuGet package or packages that match their runtime and development needs.

## Packages

| Package | Use | Target framework |
| --- | --- | --- |
| [Ifx](src/ifx/README.md) | Runtime framework and provider integrations, including Azure and Windows MSMQ | `net10.0`; `net10.0-windows` |
| [Ifx.Roslyn](src/Ifx.Roslyn/README.md) | Shared compiler-tooling contracts and models | `netstandard2.0` |
| [Ifx.Roslyn.Analyzers](src/Ifx.Roslyn.Analyzers/README.md) | C# static analysis | `netstandard2.0` |
| [Ifx.Roslyn.CodeFixes](src/Ifx.Roslyn.CodeFixes/README.md) | IDE fixes for supported analyzer diagnostics | `netstandard2.0` |
| [Ifx.Roslyn.Generators](src/Ifx.Roslyn.Generators/README.md) | C# source generation | `netstandard2.0` |

The current package version is **0.4.0**, configured centrally in [Directory.Build.props](Directory.Build.props). The Ifx runtime package includes a broad provider dependency graph. Review its [integration guides](src/ifx/README.md) and include it when those dependencies fit your application.

## Consume Ifx

Choose the package you need and add it to your project. For example, an application using the runtime library can add:

```xml
<ItemGroup>
  <PackageReference Include="Ifx" Version="0.4.0" />
</ItemGroup>
```

The main-branch publish workflow sends validated packages to GitHub Packages. Stable version tags publish to NuGet.org. Configure the matching package source and access credentials for your environment; see the [packaging guide](docs/packaging/README.md).

For packages built from a local checkout, the repository writes packages to `.nupkgs/`. Register that directory as a source in the consuming solution:

```powershell
$ifxFeed = (Resolve-Path '<path-to-vc.Ifx>\\.nupkgs').Path
dotnet nuget add source $ifxFeed --name Ifx-Local
```

Then reference the package from the consuming project. The repository's [NuGet.config](NuGet.config) configures this local feed for projects within the vc.Ifx checkout.

## Repository contents

- `src/`: five packable libraries and the Roslyn reporting command-line tool.
- `tests/`: MSTest unit and integration projects plus test infrastructure.
- `performance/`: BenchmarkDotNet projects.
- `docs/`: architecture, API, onboarding, packaging, and testing guidance.
- `scripts/`: build, validation, testing, packaging, and reporting automation.
- `.github/` and `.infra/`: repository instructions, skills, and reusable GitHub Actions quality workflow.
- `templates/component/`: a component project starting point.

The root [solution](vc.Ifx.slnx) groups the repository projects. Shared build settings and dependency versions live in [Directory.Build.props](Directory.Build.props), [Directory.Build.targets](Directory.Build.targets), and [Directory.Packages.props](Directory.Packages.props).

## Validate changes

The publish workflow runs the framework quality gate for pull requests and main-branch pushes. It builds and tests the solution, validates package contents and provenance, and publishes only validated packages. To run the repository's core checks locally from PowerShell 7 with the .NET SDK selected by [global.json](global.json):

```powershell
python scripts/Test-ProjectHierarchy.py
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj -Configuration Release -WarningsAsErrors
```

See [tests/README.md](tests/README.md) for test ownership and [docs/onboarding/readme.md](docs/onboarding/readme.md) for prerequisites and setup.

## License

Original repository material uses the [MIT License](LICENSE). Third-party material retains its own licenses and notices.
