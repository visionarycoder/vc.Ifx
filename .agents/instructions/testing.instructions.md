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

## Coverage & Complexity Policy (Long-Term)
- **Code coverage: 100% required.** MSBuild defaults to `Threshold=100` (`line,branch`, `minimum`) in `Directory.Build.targets`. The serialized runner with `-FullCoverage` defers enforcement while merging results. Its final `scripts/coverage/Test-CoverageReport.ps1` check requires every expected package to have all executable lines and branches covered. A report-only run cannot establish acceptance. Ordinary test runs do not measure it. Add tests for new/changed code rather than lowering the threshold.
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
