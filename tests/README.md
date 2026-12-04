---
title: Framework tests
doc_type: readme
status: active
last_updated: 2026-12-04
---

# Framework tests

Eight MSTest projects cover the [runtime and compiler libraries](../docs/architecture/root-library-consolidation.md) and their integrations. Place runtime unit tests in [Ifx.UnitTests](unit/Ifx.UnitTests), cross-component tests in [Ifx.IntegrationTests](integration/Ifx.IntegrationTests) and provider-specific tests in the corresponding provider project.

## Running tests

Run PowerShell 7 from the repository root. The wrapper serializes restore, build, test and instrumentation across workers. Coordinate full runs with other workers sharing a checkout.

```powershell
# Release build and all tests
./scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors

# Compile and run only the Filtering unit test scope
./scripts/Invoke-FrameworkTests.ps1 -Project tests/unit/Ifx.UnitTests/Ifx.UnitTests.csproj -TestSourceScope Filtering -TestPackage Ifx -Configuration Release -WarningsAsErrors

# Verify the ordering contract across all built-in interceptors
./scripts/Invoke-FrameworkTests.ps1 -Project tests/unit/Ifx.UnitTests/Ifx.UnitTests.csproj -Filter 'FullyQualifiedName~InterceptorOrderTests' -Configuration Release -WarningsAsErrors
```

Use `-BuildOnly` for compilation alone. A source scope limits which tests compile. A filter selects which compiled tests run. Run the complete solution before drawing conclusions about integration behavior.

The [interceptor contract test](unit/Ifx.UnitTests/Architecture/InterceptorOrderTests.cs) checks each concrete implementation for a public, readable integer `Order` declared on the type. See the [policy inventory](../src/Ifx/Proxy/Interceptors/README.md) for the expected behavior.

## Coverage

```powershell
./scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -ReportOnly
```

The runner merges coverage from the test projects under `test-results/coverage/full/<id>/`. Read `summary.md` for the combined result and `summary.json` for automation. Project evidence includes `tests.trx`, `coverage.json` and `coverage.opencover.xml`. A report-only run can finish successfully below the target. Omit `-ReportOnly` to enforce 100% line and branch coverage.
