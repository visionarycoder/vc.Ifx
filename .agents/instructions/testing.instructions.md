---
# 🔧 Copilot Instruction Metadata
version: 1.1.0
schema: 1
updated: 2026-09-09
owner: Platform/IDL
stability: stable
domain: testing
# version semantics: MAJOR / MINOR / PATCH
title: Data-Driven Unit & Integration Test Instructions
applyTo: 'tests/**,**/*Tests.cs,**/*.spec.ts,**/*.test.ts'
doc_type: instruction
status: active
last_updated: 2026-12-04
---

# Data-Driven Unit & Integration Test Instructions

## Scope
Applies to test projects and matching test files. For governed suites, the TA owns verification design and independent Test Developers implement test changes. Repository maintenance follows [AGENTS.md](../../AGENTS.md).

## Coverage and complexity
- **Coverage target.** The test-writing agent strives for 100% executable line and branch coverage. Exercise feasible cases using unit tests, and use integration tests for behavior that requires a real provider or platform.
- **PR gate.** Every instrumented executable line and branch point on a changed source line needs a hit. The full package summary remains available for tracking existing gaps. Use `Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -ChangedSince <base-commit>` on a committed candidate to reproduce the PR check. The whole-package defaults are `Threshold=100`, `line,branch`, and `minimum`. Use `-ReportOnly` without `-ChangedSince` to inspect whole-package coverage, or use `-FullCoverage` alone for the strict whole-package check.
- **Local construction.** If a path cannot be exercised on a supported test host, document the specific reason and use the narrowest supported exclusion. Prefer `[ExcludeFromCodeCoverage(Justification = "...")]` on the affected member. Explain platform-only instrumented scope in the project guidance and record any separate verification. Default coverage targets still apply to the rest of the project.
- **Cyclomatic complexity: follow best practices.** Enforced by `CA1502` at `dotnet_code_quality.CA1502.threshold = 10` (McCabe-recommended ceiling) in `GlobalAnalyzerConfig.globalconfig`. Refactor methods that exceed the threshold instead of suppressing the diagnostic.

## Unit Testing
- C#: Use centrally versioned MSTest with `[TestMethod]` and `[DataRow(...)]`.
- Use centrally versioned FluentAssertions for readable assertions (`Should().Be()`, `Should().BeTrue()`).
- TypeScript: Use a loop declaring uniquely named Playwright tests for parameterized UI tests.
- Separate test data from logic.
- Include edge cases, nulls, and boundaries.
- Use mocks/stubs for external dependencies.
- Follow Arrange-Act-Assert structure.
- Organize tests with `#region` blocks for grouping related tests.

## Test Organization Patterns
- **Extension class contract tests**: Validate static classes and public static methods
- **Threshold boundary tests**: Test exact boundaries (e.g., 84.99°C vs 85.0°C vs 85.01°C)
- **Scenario-based tests**: Gaming, server, workstation, laptop configurations
- **Hardware-specific tests**: Component-specific temperature thresholds and usage limits
- **Edge case tests**: Zero values, negative values, extreme values, null safety
- **Implementation drift prevention**: Property existence, method signature validation

## Orleans Grain Testing
- For projects that adopt Orleans, use the approved `Orleans.TestingHost` version with TestCluster for grain tests.
- Test grain interfaces separately from implementations.
- Validate grain communication patterns using `GrainFactory.GetGrain<T>(id)`.
- Test grain lifecycle (activation, deactivation).
- Use `[TestInitialize]` and `[TestCleanup]` for TestCluster setup/teardown.

## Integration Testing
- C#: Use MSTest with real services or test doubles.
- TypeScript: Use Playwright for end-to-end flows.
- Clean up state between runs.
- Validate side effects (e.g., DB writes, API calls).
- Multi-target tests: Run the targets declared by each test project on compatible hosts. Record platform-specific checks separately.

## 📝 Changelog
### 1.1.0 (2026-09-09)
- Added long-term coverage (100%) and cyclomatic complexity (CA1502 threshold 10) policy section.
### 1.0.0 (2025-10-03)
- Added metadata header (initial versioning schema).
