---
title: vc.Ifx Parallel Upgrade Plan
doc_type: plan
status: active
last_updated: 2027-01-01
---

# vc.Ifx Parallel Upgrade Plan

## Goal

Apply the current owner override and [repository instructions](../../AGENTS.md) to new work. The dated acceptance reports, original project list, dependency order and parallel map describe earlier releases. Use the current solution for project membership. Do not recreate retired packages or claim their historical sections. New maintenance assignments use a dated section and the status protocol below. A documentation-only review records the documentation checks and grants no project coverage or release acceptance.

### Component response inheritance, 2027-01-01

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2027-01-01
Notes: Changed the generic component response to an abstract base with a protected constructor. Updated the public contract and the filtering example. No instruction changes were needed. The focused Release run of `scripts/Invoke-FrameworkTests.ps1` with `-NoRestore -Filter 'FullyQualifiedName~ComponentResponseContractTests|FullyQualifiedName~ComponentRequestContractTests'` passed 3 tests. `npm run instructions:check`, `python scripts/Test-ProjectHierarchy.py` and `scripts/Test-CSharpLayout.ps1` passed. Coverage, candidate CI and release acceptance remain open.

### Code reuse technical contracts, 2026-12-29

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-29
Notes: [Phase 5](../architecture/code-reuse-contracts.md) defines 27 requirements and 32 [acceptance cases](../testing/code-reuse-acceptance.md). Local review covered the compiler, storage and reporting boundaries, all eleven Lingua actions, and the Governance prevention policy. The instruction, front matter, solution Markdown, project hierarchy, purity and C# layout checks passed. The review also checked requirement coverage, changed links and fixture arithmetic. See the pull request for the exact candidate and CI evidence. Implementation, runtime qualification and release acceptance remain separate.

### Assembly version alignment, 2026-12-08

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-08
Notes: Derive assembly identity from the public version and bump the patch to
0.5.1. The local SDK probe verified package version 0.5.1, compiled assembly
identity 0.5.1.0, and the scoped historical comparison. Candidate CI and
acceptance are pending.

### Framework Markdown authoring, 2026-12-07

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-07
Notes: Aligned existing Ifx Markdown, front matter and diagram guidance
with the framework authoring rules. Local instruction consistency against
pinned Agentic, front matter checks, VBD artifact tests and solution Markdown
passed. Candidate CI and independent acceptance are pending.

### Infrastructure adoption and component template guidance, 2026-12-07

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-07
Notes: Clarified reusable abstractions, provider placement, consumption and
the component scaffold. Compared the diagnostic guidance with the existing
VC3601 implementation. The local instruction check with pinned Agentic,
front matter, solution Markdown, C# layout and project hierarchy checks
passed. Candidate CI and independent acceptance are pending.

### Application contract ownership guidance, 2026-12-07

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-07
Notes: Clarified Ifx scope and application contract ownership in repository
and consumer documentation. Local instruction checks passed with the pinned
Agentic revision. Front matter, solution Markdown, C# layout and project hierarchy
checks passed. Candidate CI and independent acceptance are pending.

### Release integrity, architecture, and pagination, 2026-12-05

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-05
Notes: Apply the owner-selected preview language mode and prepare 5.0.5.
Verify versioned publication, component dependencies, deterministic paging,
compatibility with 5.0.4, and the MAUI Android runtime probe.

### Library release hardening, 2026-12-05

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-05
Notes: Verify main branch protections, default telemetry privacy, published
package compatibility and host consumers, dependency footprint, and
servicing updates. Merge the verified topic commits into the release branch
and publish them together as the owner-directed patch version 5.0.4.

### ASP.NET Core and .NET MAUI exception handling, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (host exception handling)
Updated: 2026-12-05
Notes: Integrate [PR #41](https://github.com/visionarycoder/vc.Ifx/pull/41) with
the 5.0.2 baseline and validate the 5.0.3 package in ASP.NET Core and MAUI
consumers. The owner selected a patch increment for this pre-adoption change.
The [earlier draft run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47486517465)
passed at `e7965e8`. The resumed candidate requires fresh package, host and
compatibility checks. The Android asset uses the mobile build's dependency
group. Verify it in a clean Release MAUI consumer. Apple target builds exposed
trim-analysis issues in the shared runtime and need a separate qualification
pass with iOS and Mac Catalyst hosts.

### Temporal catalog and clock, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex (Ifx)
Updated: 2026-12-05
Notes: Moved the clock to Temporal, separated the month catalog from its DTO,
and migrated repository callers and documentation. The owner directed keeping
the pre-adoption changes in v5. The [quality run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47494661888)
and [VBD validation](https://github.com/visionarycoder/vc.Ifx/actions/runs/47494661869)
passed for `e0db8b7`. The combined candidate uses 5.0.2 and retains the pinned
temporal API baseline. [PR #44](https://github.com/visionarycoder/vc.Ifx/pull/44)

### FilterSpec and QuerySpec correctness, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex (Ifx)
Updated: 2026-12-04
Notes: Fixed captured numeric conversions, cursor ties and EF query projection
through public FilterSpec and QuerySpec entry points in 5.0.1. The 5.x wire
contract is compatible. Release builds passed for both runtime targets with
warnings as errors. The in-process MSTest runner passed 3,919 unit cases
and nine SQLite integration scenarios. Reviewed the filtering, querying and
versioning guidance against the changed behavior. The full solution, changed
line and branch coverage, and package validation passed for implementation
commit `dfb8c54`. [Quality run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47486014389) · [VBD run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47486014404)

### Ifx compatibility and SQL Server pull request checks, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex (Ifx)
Updated: 2026-12-04
Notes: Compare both runtime targets against the 5.0.1 public API, exercise
persisted FilterSpec JSON from that release, and run live SQL Server
conformance on pull requests that can change query behavior. Both local API
comparisons passed. The Windows API check detected a deliberately omitted
MSMQ API. Nine SQLite scenarios passed, including the saved payload, and
SQL Server path selection passed for query changes and a docs-only change.
The implementation commit `cc928b2` passed the
[quality and live SQL Server checks](https://github.com/visionarycoder/vc.Ifx/actions/runs/47488782546)
and [VBD validation](https://github.com/visionarycoder/vc.Ifx/actions/runs/47488782571).
[PR #43](https://github.com/visionarycoder/vc.Ifx/pull/43) records verification
of the combined changes with the package IDs and Trusted Publishing from PR #42.

### Framework rule names and numbers, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex (Ifx)
Updated: 2026-12-05
Notes: Assigned four-digit VC IDs, named rules after their behavior and migrated
analyzer metadata, code fixes, configuration examples, tests and documentation.
Verified mapper collision and accessor fixes and the VBD layer rule in a
package-installed consumer. The [quality run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47497971062)
and [VBD validation](https://github.com/visionarycoder/vc.Ifx/actions/runs/47497971066)
passed for `57583fb`. [PR #45](https://github.com/visionarycoder/vc.Ifx/pull/45)

### Suite runtime storage adoption, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-04
Notes: Reviewed the storage guide against SqliteRevisionStore and the delivery
adapter. Local instruction, front matter, solution Markdown and C# layout checks
passed, as did the Release runtime build. Documentation only. CI pending.

### Ifx 4.2 package, SQL Server, cache auditing and recovery, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex
Updated: 2026-12-04
Notes: Verify a clean package consumer, make SQL Server an additional release
gate, add per-operation cache-hit auditing, and exercise publication restart
after delivery. The legacy FilterSpec wire removal is tracked in the 5.0 branch.

### Durable SQLite revision fencing, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex
Updated: 2026-12-04
Notes: Add private generations and guarded revision commits. Verify a competing
advance, stale retries, and publication isolation across independent connections.
The coordinated runtime continues to own authenticated admission and effects.

### Ifx 5.0 interceptor contract and layout, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex
Updated: 2026-12-04
Notes: Owner approved removing the order wrapper, requiring explicit order,
and moving interceptors to their owning capabilities. Both default pipelines
apply the shared stable order. Proxy timing wraps the built-in policies and
covers retries. Record release verification against the candidate revision.

### Coding standards and changed coverage enforcement, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex
Updated: 2026-12-04
Notes: Make AGENTS.md the entry point for standards and gates, document scoped
overrides, and enforce changed executable line and branch coverage in PR CI.

### Ifx 4.0.1 documentation, layout and interceptor review, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex
Updated: 2026-12-04
Notes: Updated the runtime guides, API index and test instructions. Normalized C# spacing and verified token equivalence before applying the version and ordering edits. All 31 built-in interceptors declare Order. Preserved public namespaces, interface defaults and the ordering adapter. The [quality run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47271563999) for 979c01d passed 4,182 tests and 48 coverage infrastructure checks. The [VBD run](https://github.com/visionarycoder/vc.Ifx/actions/runs/47271564016) passed. The final documentation revision runs both workflows again.

### C# source layout, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex; Updated: 2026-12-04; Notes: Apply path-derived namespaces and collision-only generic filenames. Verify with scripts/Test-CSharpLayout.ps1 and its fixtures. Release solution build with warnings as errors passed locally. Full verification belongs to the branch CI run.

### Continuous instruction acceptance, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-12-04; Notes: Local verification of the instruction
job and publication dependencies passed. Checked 29 scoped pairs, eight distinct
Agentic skills and 31 package manifest regressions. Isolated fixtures rejected
missing and malformed skill references. The optional analysis scan found no
docs/analysis directory. Runtime code was unchanged and coverage was not measured.
Review requires the candidate CI result. Branch rules are administered separately.

```text
npm run instructions:check
npm run instructions:check -- ../agentic
npm run frontmatter:test
npm run frontmatter:validate
npm run solution:markdown:test
npm run solution:markdown:check
npm run vbd:artifacts:test
npm run vbd:analysis:validate
python scripts/Test-ProjectHierarchy.py
pwsh -NoProfile -File tests/infrastructure/packaging/Test-PackageArtifactManifest.ps1
```

### Instruction consistency review, 2026-12-04

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-12-04; Notes: Reconciled instruction scope, active
build settings and historical guidance. The following instruction and tooling
checks passed. The optional analysis scan found no docs/analysis directory.
No runtime code changed. Runtime tests and coverage were outside this review.

```text
npm run instructions:check
npm run instructions:check -- ../agentic
npm run frontmatter:test
npm run frontmatter:validate
npm run solution:markdown:test
npm run solution:markdown:check
npm run vbd:artifacts:test
npm run vbd:analysis:validate
python scripts/Test-ProjectHierarchy.py
```

### Revision storage for delivery records, 2026-12-03

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex. Updated: 2026-12-03. Notes: SQLite revision journal, conditional
writes, request retry receipts and ordered publication. Release build passed,
4,115 tests passed without skips, five package pairs verified. No coverage
percentage measured. The caller supplies the SQLite provider and owns access.

```powershell
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -BuildOnly -Project vc.Ifx.slnx -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -Project vc.Ifx.slnx -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj
```

### Portable filters and query execution, 2026-12-03

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex. Updated: 2026-12-03. Notes: Versioned FilterSpec JSON, contract
mapping, policy checks, query composition and cursor validation. The legacy
QueryFilter API keeps local predicate support. See [[../filterspec/README|migration]].
Release build passed with zero warnings and errors. All 4,113 tests passed with
zero skips, including 19 integration tests. Five package pairs passed verification.
All 18 dry benchmark cases ran. No coverage percentage or performance baseline
was measured. Relational execution was verified on SQLite only.

```powershell
npm run frontmatter:validate
npm run solution:markdown:check
python scripts/Test-ProjectHierarchy.py
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -BuildOnly -Project vc.Ifx.slnx -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -Project vc.Ifx.slnx -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj
pwsh -NoProfile -File scripts/Invoke-FrameworkBenchmarks.ps1 -Project Ifx -Job Dry -Filter '*FilteringBenchmarks*'
```

### Framework namespace migration, 2026-12-03

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-12-03; Notes: Version 2.0.0 moves runtime, compiler
and test namespaces to vc.Ifx. Package and assembly names are unchanged.
The Release build passed without warnings. All 4,103 tests passed with no skips,
including an exported namespace check. No coverage measurement.

```powershell
python scripts/Test-ProjectHierarchy.py
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -BuildOnly -Project vc.Ifx.slnx -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -Project vc.Ifx.slnx -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Configuration Release -WarningsAsErrors -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj
```

### Portable FilterSpec and provider QuerySpec, 2026-12-03

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-12-03; Notes: Implemented fluent composition, typed
JSON transport and provider parameterization. Both runtime targets built with
zero warnings. 314 scoped unit cases and all 16 integration cases passed.
Recovered the displaced framework primitives and configuration section while
preserving the other public contracts. The unrestricted Release run passed
4,102 tests with zero failures or skips. The solution build had zero warnings
and errors. Package checks passed for all five package and symbol pairs.
No coverage measurement.

```powershell
python scripts/Test-ProjectHierarchy.py
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors -NoRestore -BuildOnly
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project scripts/packaging/CompilerHostSmoke.proj -Configuration Release -WarningsAsErrors -BuildOnly
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project src/Ifx/Ifx.csproj -BuildOnly -NoRestore -WarningsAsErrors
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope 'Filtering;Querying;Extensions' -Filter 'FullyQualifiedName~Filtering|FullyQualifiedName~Querying|FullyQualifiedName~Extensions.Month' -WarningsAsErrors -NoRestore
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project tests/integration/Ifx.IntegrationTests/Ifx.IntegrationTests.csproj -NoRestore -WarningsAsErrors
```

### LSI build and test evidence integration, 2026-11-28

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-11-28; Notes: Added run evidence bound to the
fresh build identity, exact source revision, test/TRX hashes, test selection,
workflow identity, and hashed CI/test tooling. Hosted CI passed the warning-free
Release solution build, all 4,083 tests with zero failures or skips, ten LSI
evidence checks, 36 build-provenance checks, project hierarchy validation, and
package/compiler quality gates. The local full-test attempt timed out in the
VSTest data collector; the hosted run completed the serialized suite successfully.

## Current owner override, 2026-11-23

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Orchestrator; Updated: 2026-11-23; Notes: The repository owner directs
consolidating Ifx.Integrations, Ifx.Integrations.Azure, and
Ifx.Integrations.Windows into the Ifx project, assembly, and package. This
supersedes earlier project-separation and platform-package guidance in this
plan. Track the work and verification in
[the integration consolidation plan](integration-consolidation-plan.md).
Keep source groups organized for later extraction into reusable slices.


### Consumer design baseline checks, 2026-11-09

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-11-09; Notes: Owner assigned closure of the
three-repository bootstrap, reuse and design-conformance gaps. Scope is a portable
consumer design-lock checker, mutation tests and adoption instructions. Existing
compiler tooling and packages remain the reusable foundation. Platform identity,
isolation and integration provisioning require a separate platform decision.
On 2026-11-09 the owner selected portable checks first and left platform selection
open. Continue effective-build inspection, semantic component-call checks and a
fictional consumer verification fixture within this workstream. No application
baseline or platform permission configuration is assigned.

Portable delivery now includes evaluated MSBuild profiles, package and assembly
byte checks, generated-source inspection and semantic component references through
the existing Reporting host. The fictional two-component consumer uses the actual
local Ifx package. The existing interceptor generator is exercised against allowed
and forbidden contract policies. No application design or approval is fabricated.
Platform identity, isolation and deployment remain outside this selected portable
scope. Runtime proxy composition must still be verified in each consuming project.

Portable implementation verification completed: 16 Python checks passed, including
five opt-in evaluated-consumer cases. The serialized Release run passed 576 reporting,
proxy and design-conformance tests with warnings as errors, no failures/skips
(`test-results/tests/Ifx.UnitTests/af2b6253d9074b5a8d5ef8b1ffba5ebb/tests.trx`).
Frontmatter validation passed for 681 files; hierarchy validation passed for 19
projects. This status records local portable implementation delivery, not project
phase acceptance, protected-platform enforcement or full closure of operational gaps.

### 0.2.0 release preparation, 2026-11-11

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Copilot; Updated: 2026-11-11; Notes: Added the missing metadata header
and prepared draft release notes and local evidence. This status covers preparation
only; it does not authorize or assert release acceptance or publication.

Draft 0.2.0 release notes:
- Added Redis-backed proxy caching with an in-process L1, Redis L2, and Pub/Sub
  invalidation. Disconnected subscribers can retain stale L1 entries until expiry.
- Added S3 object storage and Kafka messaging providers.
- Added Redis, S3, and Kafka readiness checks and OpenTelemetry OTLP setup.
- Updated package versions to 0.2.0.

Local evidence: frontmatter validation passed for 183 files. The preceding
offering expansion records the 4,083 passing tests and eight validated package
and symbol pairs. These checks ran on a working tree, not an approved release
commit. Coverage collection did not run, and live Redis integration was not
tested. Review and merge the intended changes, verify applicable release gates
for the approved commit, obtain approval, and run hosted checks before tagging
or publication. No tag, push, publication, or hosted acceptance is claimed.

### Offering expansion, 2026-11-11

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-11-11; Notes: Added an in-process L1 cache and Redis
Pub/Sub invalidation for key writes, removals and generation clears. The L2
generation uses Redis atomic increments to prevent stale clear messages from
regressing local cache state. The Redis connection is shared with IDistributedCache.
No remote publication is claimed.

Verification: the serialized Release solution run passed 4,083 tests across eight
test projects with warnings as errors, zero failures and zero skips. Project
hierarchy validation passed for all 19 solution projects. Package/compiler smoke
passed eight package/symbol pairs, 22 package-validator checks, compiler and IDE
host checks, and eight release-inventory mutation rejections. All eight archives
were produced at version 0.2.0. The coverage runner stopped before collection
because it requires exactly two test projects; this repository currently has more.

### Unpublished API cleanup and initial version, 2026-11-08

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-11-08; Notes: Owner confirms there is no published
versioned release and rejects compatibility adapters. Remove duplicate FilterSpec
contracts, migrate consumers to canonical namespaces, retain one query engine,
and establish shared initial SemVer 0.1.0 for all production packages.

Removed the duplicate vc.Ifx.FilterSpec AST, expression facade and translation
adapters. Public specifications now reside in Ifx.Filtering and Ifx.Querying;
QueryPlan is the single internal provider-composition engine. EF extensions now
reside in Ifx.Querying.EntityFrameworkCore. Updated grouped/paging documentation
and consumers. Removed the duplicated test-only Constants compatibility class;
tests now exercise the production IfxConstants, including version 0.1.0.

Serialized Release solution checks passed all 4,050 tests across eight projects,
zero failures/skips and no build warnings/errors
(test-results/unpublished-api-final-tests.log). Package validation passed all eight
0.1.0 package/symbol pairs, compiler consumer checks and release-artifact mutation
checks (test-results/unpublished-api-packages.log). Copied the 16 validated archives
to .nupkgs for use by other projects. A clean external consumer restored Ifx 0.1.0
from that local feed, built and executed portable filtering/query composition
(test-results/unpublished-api-local-feed.log). Hierarchy and frontmatter checks
passed. No remote publication or new coverage percentage is claimed.

### Owner-assigned review remediation, 2026-11-08

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Codex; Updated: 2026-11-08; Notes: Implemented owner-selected review items
1, 2, 4, 5, 6 and 7: safe EF execution, scoped channel dispatch, useful release
checks, working contract analysis, lightweight interceptor templates, and shared
filter/query implementation with distinct boundary and execution concerns.
The owner explicitly authorized removing release gates that add no value. The
active release criteria supersede historical exact 100% coverage/report-provenance
requirements below; optional diagnostic scripts retain their historical contracts.
Items 3 and 8 are outside this assignment.

Verification: serialized Release solution tests passed all 4,048 tests across eight
projects, zero failures/skips and no build warnings/errors
(test-results/review-remediation-final-tests.log). The runner now preserves and
checks each suite's TRX instead of overwriting solution results. Regressions cover
delayed SQLite paging, scoped handler creation/disposal, shipped contract markers,
compilable templates, disabled-by-default preferences, shared predicate wire
compatibility and reusable query shapes.

Serialized package smoke passed eight package/symbol pairs, 22 package-validator
checks, isolated compiler loading/execution/code-fix application, schema v2 release
staging and eight malformed-artifact rejections
(test-results/review-remediation-packages.log). The 31 legacy artifact regressions
also passed (test-results/review-remediation-manifests.log). Hierarchy validation
and Markdown frontmatter checks passed. No publication, hosted CI execution, IDE
UI acceptance or new coverage percentage is claimed.

Upgrade and expand the `vc.Ifx` framework packages so each project is production-quality, independently testable, package-ready, and covered by unit tests at 100% line and branch coverage for its public and internal framework behavior.

This plan is optimized for multiple agents working in parallel. Agents should claim one project or one dependency-gate workstream at a time, update the status checkboxes before editing, and avoid changing another agent's project unless the dependency contract requires it.

## Historical acceptance before consolidation

As of 2026-09-10, all 28 libraries and local Gates 1, 2, 3 and 5 are accepted:
31 of 32 workstream statuses are Complete. Gate 4 is Blocked on authorized review/
merge, required checks, feed access/publication, and the development IDE environment.
Hosted Linux execution and exact artifact transfer verification passed for draft
PR #9; see [external acceptance](external-acceptance-20260910.md) for the tested
revision, commands, results, and remaining access requirements.
Hands-on documentation/compiler IDE acceptance remains explicitly unverified.
No implementation subagent remains active. Do not reclaim completed packages from
historical worker notes; the current Status/Owner line supersedes those handoffs.

[Final local verification](local-verification-20260910.md) records the exact fresh
build, 3,632 passing tests, all 28 strict 100% line/branch results, passed report,
28 validated package/symbol pairs, regression commands and remaining external checks.
There are 36 solution projects; tests, benchmarks, reporting host and documentation
are not library packages. Generic checklists below define ongoing policy, not extra
unclaimed workstreams. Completion here is local acceptance, not publication.

## Follow-on Plan

[Plan 2: Framework Optimization](framework-optimization-follow-on-plan.md) extends this
modernization with API compatibility, reliable performance baselines, measured hot-path
improvements, trimming/Native AOT, stronger behavioral tests and public documentation.
Its P2-00 handoff gate prevents implementation from overlapping this plan's active final
verification. A primitives integration-package split has a separate major-version approval
gate. This link does not change any current workstream's ownership or completion status.

### Trusted NuGet publishing, 2026-12-04

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex (Ifx)
Updated: 2026-12-04
Notes: Align five package IDs with the vc.* publishing policy and use GitHub OIDC
for stable NuGet.org releases. Local checks passed for package metadata in five
source projects, 31 artifact-manifest regressions, workflow structure, and
instruction consistency against pinned Agentic skills. Compiler consumption and
hosted verification belong to the candidate CI run.

## Status Protocol

Use exactly one active status per project or gate.

- [ ] Ready
- [ ] In-flight
- [ ] Blocked
- [ ] Complete

When claiming work, add an owner and date:

`Owner: <agent or initials>; Updated: yyyy-mm-dd; Notes: <short reason>`

## Completion Standard

Every project is complete only when all of these are true:

- [ ] Public API reviewed for minimal, framework-level contracts.
- [ ] Project references point only inward to stable dependencies.
- [ ] Package metadata is correct: `PackageId`, description, tags, readme, license, repository.
- [ ] Nullable warnings, analyzer warnings, and XML documentation warnings are resolved or deliberately documented.
- [ ] Unit tests cover all public behavior, edge cases, failures, cancellation paths, and DI registration paths.
- [ ] Coverage is 100% line and branch for the project, excluding generated code by explicit rule.
- [ ] The serialized Release build of `vc.Ifx.slnx` passes with 0 warnings.
- [ ] Targeted test run for the project passes.
- [ ] Full suite passes or any unrelated failure is recorded with evidence.

## Target Framework and Language Version Standard

- The consolidated runtime targets `net10.0` and `net10.0-windows`. The Roslyn core, analyzers, generators and code fixes target `netstandard2.0`. Reporting targets `net10.0`. Read other targets from the projects in the current solution.
- Follow [AGENTS.md](../../AGENTS.md) for the SDK and language baseline. Verify evaluated properties for any changed project. Framework compatibility and language version are separate concerns.

## Dependency Order

Use these waves as coordination hints. The dispatch readiness rules below determine whether a specific agent can claim a section.

1. Foundation contracts:
   `vc.Ifx.Abstractions`, `vc.Ifx.Primitives`, `vc.Ifx.Storage.Abstractions`, `vc.Ifx.Secrets.Abstractions`, `vc.Ifx.Roslyn`, `vc.Ifx.Generators.Abstractions`.
2. Pure framework logic:
   `vc.Ifx.Filtering`, `vc.Ifx.Querying`, `vc.Ifx.Pipeline`.
3. Provider packages:
   `vc.Ifx.Storage.Local`, `vc.Ifx.Storage.Ftp`, `vc.Ifx.Storage.Azure.Blobs`, `vc.Ifx.Secrets.Local`, `vc.Ifx.Secrets.Azure.KeyVault`, `vc.Ifx.Storage.Azure.Tables`, `vc.Ifx.Messaging.Azure.Queues`, `vc.Ifx.Proxy.Http`, `vc.Ifx.Proxy.AspNetCore`, `vc.Ifx.Filtering.EntityFrameworkCore`, `vc.Ifx.Pipeline.Grpc`.
4. Cross-cutting packages:
   `vc.Ifx.Proxy`, `vc.Ifx.WebApi`, `vc.Ifx.Observability`, `vc.Ifx.Analyzers`, `vc.Ifx.CodeFixes`, `vc.Ifx.Generators`, `vc.Ifx.Reporting` or `vc.Ifx.Roslyn.Reporting`.
5. Aggregator:
   `vc.Ifx`.

## Dispatch Readiness

The plan is ready for parallel execution when every section has exactly one active status and every agent can determine whether the work is independent, prerequisite, or blocked by a named dependency.

- [x] Gate workstreams are ready to claim immediately.
- [x] Foundation projects are ready to claim immediately.
- [x] Pure framework logic projects are ready to claim after any directly consumed foundation contract is either unchanged or explicitly marked stable in that project's Notes line.
- [x] Provider and cross-cutting projects are ready to claim after their direct abstractions are stable, or when the agent's scope is documentation, tests, packaging, or local refactoring that does not change shared contracts.
- [x] Aggregator work is ready only after the packages it aggregates expose stable public contracts.
- [x] Design artifacts named in this plan are ready to create immediately and should be created before implementation work that depends on them.

## Agent Claim Template

Agents claim work by editing the target section header block before implementation:

`Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete`

`Owner: Agent <letter or name>; Updated: yyyy-mm-dd; Notes: <exact scope and expected verification command>`

Agents complete work by updating the same block:

`Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete`

`Owner: Agent <letter or name>; Updated: yyyy-mm-dd; Notes: <verification command and result; coverage result; remaining known unrelated failures>`

Agents block work by updating the same block:

`Status: [ ] Ready [ ] In-flight [x] Blocked [ ] Complete`

`Owner: Agent <letter or name>; Updated: yyyy-mm-dd; Notes: <blocking package, missing contract, exact decision needed>`

## Shared Gates

### Gate 1: Test Infrastructure

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: Coverage infrastructure 48 checks, build provenance 29 real checks including resource/protobuf inputs, and reporting exit regressions passed. Local implementation accepted. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator; Updated: 2026-09-10; Notes: Accept F2 handoff and claim only Gate 1 for embedded-resource/protobuf input hashing and inventory regression checks. Direct dependencies are existing CaptureIfxBuildInputs and BuildProvenance contracts; required artifact docs/testing/build-provenance.md. No package contract decision is blocked. Verify real provenance fixtures and package wrapper regressions before fresh global capture; final completion remains pending.

Prior F2 handoff (preserved):
Prior owner record: Owner: Infrastructure worker (F2 local handoff to Orchestrator); Updated: 2026-09-10; Notes: F2 implemented and shared source frozen. Fresh compilation captures DLL/PDB/test/output dependencies, compile/reference/props/assets/config inputs and evaluated settings; completed identity SHA256 anchors NoBuild pre-test and post-Coverlet checks, copied framework payload equality and exact consumed coverage identity. Bound reports reuse prebuilt host without restore/build. Test-BuildProvenance.ps1 passed 23 real isolated zero-reference fixture checks (fc6546a893c44506a9dfd68a6a84b8ae); Test-CoverageInfrastructure.ps1 passed all 48 including original 15 (f64bcdc1a082410fbcd745e75d83744b). Fresh scoped Release BuildOnly capture test-results/provenance/ef-build-05 passed zero warnings; matching NoBuild EF+Infrastructure run passed 5/5, zero skips, strict 9/9 lines and 4/4 branches (490f245891254af7a2396eb852d1cee2); bound report passed with zero issues. Exact commands/contracts: docs/testing/build-provenance.md. Reporting compatibility Test-ReportingInfrastructure.ps1 remains explicitly handed to Orchestrator before final capture; Jason owns F1/F3 and adds provenance self-test before authoritative build. No broad suite/build/pack by this work. Prior global-20260910-01 and 3617 unit + 15 integration/28 strict modules predate F2 and cannot be retroactively attested. Orchestrator owns new fresh global build/coverage/report/verified 28-package checkpoint and acceptance; keep In-flight. Docs CLI14 handoff with explicit unverified IDE limitation remains accepted below; Nash owns dependency inventory. No active commands or further shared infrastructure edits planned.

Prior documentation handoff (preserved): Owner: Infrastructure worker (documentation project local handoff); Updated: 2026-09-10; Notes: Multi-source handoff preserved below. Docs correction implemented after coordinating with Orchestrator: installed .NET SDK imports, net10/C#14, non-NuGet/no-code/no-output project; solution now has one real docs Project entry and no manual docs File entries. `tests/infrastructure/docs/Test-DocumentationProject.ps1` passed 14 mutex-serialized checks: 65 matching relative document items, new nested document auto-discovery, standalone restore/build/clean/pack/Rebuild and CLI design-time target, warning-free mixed-solution Release build, no docs obj/bin/.no-output directories. Artifacts test-results/docs-project/97a0183382a744cb9ffcb6d700d3678c. Actual Visual Studio load/refresh unverified: vswhere found SSMS only; SDK/item CLI proof is not IDE proof. Orchestrator must include docs in its owned dependency-audit inventory; request relayed, no unauthorized validator edit. Project/solution files frozen; no Directory.Build edits, source/package changes, full tests or packs by this correction. Exact evidence/remaining IDE check: docs/packaging/documentation-project-integration.md. Orchestrator owns final global build/suite/coverage/pack and acceptance; status remains In-flight.

Prior multi-source handoff (preserved): Owner: Infrastructure worker (multi-source local handoff to Orchestrator); Updated: 2026-09-10; Notes: Bounded enhancement implemented: canonical semicolon-delimited literal folders/root .cs files, no traversal/wildcards/reparse points, source/reference-sensitive SHA256 output identities and independent restore assets; single-scope commands remain valid, full-source CI remains unfiltered. Build/coverage selection provenance is recorded and validated by reporting; Compile source fingerprints unchanged. `Test-CoverageInfrastructure.ps1` passed 48 checks including original 15 and exact source/reference/output inventories (1ad49a43611c435e8ff7c1ac755be15e); reporting host 8/8 passed (a99db00925df413cab051d50bb0f44f8). `Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Filtering.EntityFrameworkCore -TestSourceScope 'Filtering/EntityFrameworkCore;Infrastructure' -TestPackage vc.Ifx.Filtering.EntityFrameworkCore -WarningsAsErrors` passed 5/5, zero warnings, 14/14 lines and 4/4 branches strict (e22a277ba26d4877b0ee90d3f74b9b69). Proxy five-folder selection verified but Proxy-only reference cannot compile legacy Logging/Authentication; those require aggregator/Proxy.AspNetCore. Owner may omit TestPackage to retain all centralized references, with coordinated dependency build. Literal-root aggregator selection verified, not executed. Exact failed attempts and commands: docs/testing/multi-source-selection-verification.md. No package source edits, global suite, final pack or remote actions. Local scope handoff ready; keep In-flight because Orchestrator owns final global build/tests/coverage/pack and acceptance.

Prior local handoff evidence (preserved): Owner: Integration regression worker (implementation-ready handoff to Orchestrator); Updated: 2026-09-09; Notes: IMPLEMENTATION READY for bounded integration scope only: replaced PlaceholderIntegrationTests with 10 Proxy+Http cases and 5 Filtering+Querying+EF SQLite cases plus integration README. Stable public APIs consumed through real scoped DI/core retry/HTTP transport and real in-memory SQLite; no package source, shared script or reference edits by this worker. Infrastructure supplied SQLite reference. Full unfiltered `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project tests/integration/Ifx.IntegrationTests/Ifx.IntegrationTests.csproj -WarningsAsErrors` passed 15/15, zero failed/skipped and no build warnings; artifact test-results/tests/vc.Ifx.IntegrationTests/6c57f007ce8b45949b8dadafe7146a9f/tests.trx (empty filter/source/package scopes confirmed). Initial run a79db6b13686485c9bc6cff97c6dd3df had 11 pass/4 test-assumption failures corrected without package changes: StreamContent exposes a wrapper; nullable CLR string calls need explicit guards. Existing Observability/PipelineIntegrationTests already covers DI trace/metrics success/failure/cancellation, so not duplicated. No new coverage measurement; this is not module 100% proof. Final verification explicitly handed to Orchestrator: full combined suite/coverage, warning-free whole-solution build, packaging and gate acceptance remain global. Keep In-flight, returning after verified bounded scope. Prior infrastructure evidence follows: Infrastructure milestone implemented by Test Infrastructure worker: shared mutex; fresh JSON/OpenCover and exact per-package line/branch gates; zero-test rejection; generated-only exclusions; late MSBuild test configuration; isolated TestSourceScope/TestPackage; all 27 references in both centralized tests; SDK 10.0.401/C# 14.0, stable analyzer 5.9.0, deterministic builds, Git-derived branch metadata. `pwsh -NoProfile -File tests/infrastructure/coverage/Test-CoverageInfrastructure.ps1`: 15 checks passed on the final rerun, including scoped/full source/reference/output isolation. Scoped Filtering collection proved 77 passing tests and 341/347 lines, 304/336 branches at that checkpoint; Orchestrator subsequently reports 81 tests/100% lines and branches. Secrets.Abstractions smoke proved 14 tests, 3/19 lines, 0/2 branches and strict rejection; zero-test filter intentionally failed. SQLite EF 10.0.0/native 3.53.3 restore/build and `Invoke-FrameworkTests.ps1 -TestSourceScope Infrastructure -TestPackage vc.Ifx.Filtering.EntityFrameworkCore -Filter FullyQualifiedName~SqliteNativeDependencyTests` passed 1 native/relational smoke test without warnings. Full unit baseline hung and was aborted: 2,239 recorded results, 2,191 passed, 47 failed, 1 skipped; total discovery/completion unproven, not a zero-test run. Exact failures: docs/testing/initial-unit-baseline-2026-09-09.md. Orchestrator explicitly owns final warning-free global build, complete suite/discovery, combined 100% coverage, and final repack; criteria remain unproven, so In-flight. Shared root metadata remains with infrastructure worker, now assigned Gate 4. No speculative helpers or package behavior edits.

- [x] Decide whether to keep one unit-test project or split test projects per package: one `vc.Ifx.UnitTests` project for unit coverage, one `vc.Ifx.IntegrationTests` project for cross-package integration coverage.
- [x] Add package-level coverage collection and reporting: both test projects use coverlet.msbuild 6.0.4. Late-evaluated `Directory.Build.targets` defines opt-in JSON/OpenCover collection. `scripts/Invoke-FrameworkTests.ps1` serializes operations with a repository-scoped named mutex, rejects zero tests, and writes fresh package/run-specific artifacts. See tests/README.md.
- [x] Wire 100% line/branch enforcement into Gate 4 CI. Coverlet defaults to `Threshold=100`, `ThresholdType=line,branch`, `ThresholdStat=minimum`; the wrapper validates exact counts for every expected module after merging only current-run reports. Wiring and full combined local execution pass; hosted execution remains Gate 4 external acceptance.
- [x] Define generated-code exclusions: `GeneratedCodeAttribute` and generated C# files under `**/obj/**/*.cs` only; test assemblies excluded by exact name, external assemblies outside framework scope. Handwritten records, async state machines, and auto-properties remain instrumented; no CompilerGeneratedAttribute exclusion. Missing modules/empty reports fail.
- [x] Add deterministic clock, random, filesystem, HTTP, Azure, and logging helpers only when actual tests need a shared helper; existing needed fixtures satisfy this conditional policy, with no speculative universal helper package. Coverage infrastructure passes 48 regression/evaluation checks.
- [x] Verify every project under `src/` is included in `vc.Ifx.slnx`: final coverage preflight passed for all 28 source projects and both centralized tests, and both test projects directly reference all 28. Repeat this check for every new source/test project.

### Gate 2: Package Metadata

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: All package metadata/README/XML/PDB/Source Link and compiler payload checks accepted; 54 benchmark Dry cases passed. Local implementation accepted; IDE behavior remains external acceptance. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (bounded packaging remediation handoff); Updated: 2026-09-10; Notes: LOCAL REMEDIATION VERIFIED. Explicitly authorized CodeFixes csproj removal of unused Analyzers project reference/bundled DLL after reconfirming no PE binary dependency. No provider executable or global Directory source changes. Red artifact dbcd31f85ca74b71879bc1e252cc526b emitted IFX1000 twice. Green `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj -WarningsAsErrors` artifact b096e65d29104d539734b3e9247c8502 passed: five fresh stable 1.0.0 archives; 19 validator checks (14 rejected mutations including duplicate analyzer reintroduction); 48 extracted host/MEF/private-load/action/export checks; six compiler consumers; combined actual fresh-cache NuGet IFX1000 exactly once and CodeFixes-only no analyzer dependency/no IFX diagnostics. Zero warnings/errors; metadata hashes unchanged during run; mutex/-m:1/-p:BuildInParallel=false. Exact manifests/SARIF/red-green detail in scripts/packaging/compiler-host/README.md. CodeFixes package README documents separate analyzer installation and test-only Analyzer reference; Nash owns catalog/support-matrix/generator-contract reconciliation, untouched. Jason's requested backward-compatible -PackageDirectory supported in Test-PackageValidation.ps1; Validate-Packages/new artifact manifest/YAML untouched. No new framework coverage measured because provider executable source unchanged; accepted 96 strict100 remains prior evidence. In-flight for final global 28-package/tested-snapshot acceptance and actual IDE/older-host limits; no publishing or commits.

Prior local Gate 2 handoff: Owner: Infrastructure worker (authorized handoff from Package Metadata worker); Updated: 2026-09-09; Notes: Local benchmark/metadata milestone implemented; In-flight only for final stable-source snapshot/global acceptance. Four existing non-packable benchmark projects now exercise 31 methods/54 cases across results/identifiers, Filtering/Querying, Proxy/Pipeline/HTTP and actual local storage. Shared mutex runner retains fresh reports, enforces stable Release/non-packable metadata and one-node child builds, rejects missing measurements, and leaves power plan unchanged. `Invoke-FrameworkBenchmarks.ps1 -Project Core,Filtering,Storage -Job Dry` passed 38 cases (787f99bf01244249ab9af4200a554e51); Proxy Dry passed 16 (af7ffce467914ffd8185950d9880a8ca); final replacement/overwrite fixture rerun passed 14 (cb3a6d8023e04878baec1eae46334dcf). Bounded Core IdentifierBenchmarks.Serialize Short passed three measurements (90f0df68c6164939a36909782a1162c8), not a reliable baseline. All final benchmark builds zero warnings; exact commands, unsuccessful attempts and limitations in docs/packaging/performance-audit.md. Mutex-serialized `Validate-Packages.ps1 -MetadataOnly -SkipDocsCheck` passed 28 libraries plus six non-packable tests/benchmarks; reporting host separately non-packable. Stable analyzer 5.9.0/C#14 and Git-derived branch corrections reconciled in verification.md; historical 27-package/18-validator-check pack remains historical. PowerShell parsing/project discovery regression and diff checks passed. No framework coverage measured by benchmarks; no active package source edits, final pack, full suite rerun or remote actions. Orchestrator owns final warning-free integration build, complete suite/100% coverage and fresh 28-package snapshot; hosted execution/settings are separate future gates, not prerequisites for this local milestone.

- [x] Normalize `PackageId` for every project to its project name.
- [x] Add package descriptions and tags per package.
- [x] Ensure each package has a package readme.
- [x] Ensure source link and symbols are preserved.
- [x] Prevent aggregator-only dependencies from leaking into small packages.

### Gate 3: Contract Boundaries

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: Accepted reviewed compatibility boundaries and bounded generator/code-fix contracts. Dependency audit passed 36 projects/28 libraries and 25 probes. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Final verification handoff (2026-09-10): implementation ready; awaiting global integration. Only Gate 3 is claimed by Nash; aggregator source remains frozen. Prior authorization bridge, named storage, portable composition, Azure retention and namespace-documentation requests are resolved with evidence in package-boundaries.md. Orchestrator explicitly accepts bounded v1 serialization, bounded CodeFixes selection and compatibility option classes/SDK surfaces. Final combined verification and actual IDE acceptance remain Orchestrator; historical global evidence does not certify subsequent pack/infrastructure changes.
Prior owner record: Owner: Nash (bounded Gate 3 documentation reconciliation); Updated: 2026-09-10; Notes: implementation ready; awaiting global integration. FINAL VERIFICATION explicitly handed to Orchestrator. Bounded docs reconciliation done; all global statuses remain In-flight. Added explicitly assigned scripts/Test-FrameworkDependencies.ps1 scope: live no-build command passes 36 projects/28 libraries/exactly one declared non-packable docs Project; -SelfTest passes 25 probes, fixtures test-results/dependency-audit/112648a24d724a40a02974dae33cd863. Docs CLI 14 checks (97a0183382a744cb9ffcb6d700d3678c) accepted, no development IDE installed/proven. Catalog/matrix now record three exports/four diagnostic IDs, 15 retired providers, CodeFixes separate Analyzers installation and accepted package-owner evidence b096e65d29104d539734b3e9247c8502 (48 host/19 validator/6 compiler/2 fresh-cache consumers). Endpoint v1 serialization and CodeFixes selection explicitly accepted; no new diagnostics/APIs or source edits. Routing centralization, GEN002/location notes, Grpc suppression removal and boundary resolutions reconciled. Historical global-20260910-01/3c71dc66f5aa4fe9a29a5f20af0f7554 remain historical until active pack/infra integration. CLAIMED only Gate 3 after explicit Orchestrator handoff; Epicurus review closed. Own diagnostic catalog, CodeFixes matrix, endpoint generator contract, Pipeline.Grpc README, boundary resolution annotations and acceptance audit; narrowly reconcile inactive Proxy/Grpc/Generators/CodeFixes checklists only. Accept frozen bounded v1 payload validation; arbitrary DTO/custom-converter correctness remains consumer-tested. Preserve IDs/public APIs, source freeze, compatibility option classes and all global In-flight statuses. Do not edit active Gate 1/2/4 Notes or infrastructure. Reconcile current SDK docs Project without claiming IDE proof. Prior reviewer handoff/history: READONLY REVIEW finished for Filtering/Querying/Primitives; findings/evidence in docs/architecture/verified-package-review.md only. F1 P2: ExpressionToFilterNode.Format truncates TimeOnly seconds/fractions in supported captured membership and collection Contains, causing false-negative exact values and false-positive minute values. Source path plus .NET 10.0.11 BCL format/parse probes verified; new package repro/test not executed (long reflection probe launch denied). Request Orchestrator fix assignment; no P0/P1 identified, no additional actionable Querying/Primitives contract violation, explicit security/culture/provider/default-value residual risks documented. Read existing exact coverage summaries and TRX: Filtering 81/81 tests, 356/356 lines and 352/352 branches; Querying 110/110, 323/323 and 156/156; Primitives 376/376, 403/403 and 196/196. These are prior measurements, not a new suite/coverage claim. No package/test/shared-file edits or full build; only this Gate 3 owner/notes and review document changed. Prior Nash audit/global handoff preserved. Final fix verification and global suite/coverage/build/package acceptance explicitly remain Orchestrator; keep In-flight, returning after bounded review. Prior audit evidence: Final audit ready for delegation; remains In-flight for owner contract decisions/global acceptance. Changed only package-boundaries.md, dependency validator and this Gate 3 block; no active package/reporting source edits. Live validator and independent directory-vs-solution XML comparison pass: 28 libraries + 2 tests + 4 benchmarks + 1 reporting host = 35 projects, no missing/extra/duplicate project entries. Validator now includes script hosts and protects abstraction/compiler/aggregator edges; `pwsh -NoProfile -File scripts/Test-FrameworkDependencies.ps1 -SelfTest` passed 16 probes, fixtures test-results/dependency-audit/b766ea894ef54611bac920c88ff6aa17. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Filter 'FullyQualifiedName~MethodNestingPolicyTests|FullyQualifiedName~Reporting.ReportEngineTests'` passed 35/35; TRX 49c1e02655b747cba37d755d49533f48. IFX1100 exact metric properties and common-scope traversal are compatible with reporting; all-method/expression-body scope, fixed Review>4 and independent generated exclusions intentionally differ. No new coverage measurement or full gates run. Delegate Proxy authorization-port bridge and Azure dependency decision; aggregator portable-storage registration and storage README drift. Named-options finding was repaired concurrently by aggregator owner and rechecked in source; its regression/coverage evidence remains with owner. Namespace/API compatibility inventory includes four vc.Ifx aggregator types, Observibility spelling, clock prefixes and provider namespace spellings; preserve identities, request documentation/compatibility tests rather than renames. Orchestrator retains final combined gates. Returning immediately; no aggregator source work until explicit handoff.

- [x] Define which contracts belong in abstractions versus implementation packages. Current ownership map includes Reporting and documented compatibility exceptions.
- [x] Reconcile duplicate contracts across proxy, storage, secrets, and pipeline packages: canonical authorization bridge implemented; semantically distinct ports and published compatibility identities retained under explicit 2026-09-10 acceptance, not deleted or renamed.
- [x] Keep providers behind their owning interfaces/options boundaries. Accepted compatibility exception: existing public option classes retain identity/mutability/equality; "records" does not require an uncoordinated C# record conversion or duplicate SDK wrapper.
- [x] Confirm no shared domain-object library is introduced. Legacy organization-specific aggregator namespaces are retained API identities, not new domain types.
- [x] Ensure new cross-boundary types are commands, facts, records, and results; explicit retained compatibility exceptions cover filesystem APIs, Type/object registration descriptors and Azure Queue/Table SDK adapter ports, not a new shared domain-object library.
- [x] Verify `vc.Ifx.slnx` lists every project under src/tests/performance/scripts/docs: live 2026-09-10 audit passes 36 projects/28 libraries, including exactly one explicitly non-packable docs Project. All 25 validator probes pass; 14 separate docs CLI checks are recorded, actual IDE behavior unverified.

### Gate 4: CI/CD Wiring

Status: [ ] Ready [ ] In-flight [x] Blocked [ ] Complete
Owner: Orchestrator (external acceptance); Updated: 2026-09-10; Notes: Hosted Linux quality run 34501314692 passed for draft PR #9 head 623257381f3c95d3e35a48b7cab0fae6e35e97dc, test-merge revision 7586ccfaa2bbe96a9e7fcd76aed182afb461f381: warning-free full build, 3617 unit + 15 integration tests, no skips, exact 9408 lines/5332 branches across 28 libraries, report passed/issues0, 28 validated 1.0.0 package/symbol pairs. Downloaded both artifacts, verified GitHub ZIP digests, exact 58-file package manifest and build/coverage hash bindings. Fixed two hidden-file provenance defects and five test portability/locking fixtures without runtime API changes or weaker gates. Local provenance34, wrapper12 and targeted371 passed. Exact evidence: docs/planning/external-acceptance-20260910.md. Blocked on authorized PR review/merge, required-check enforcement and feed permissions/credentials, authorized publication, and development Visual Studio installation/interactive acceptance. Main is unprotected and its sole ruleset disabled; integration administration read returns403. No settings changed, merge, or publication; no running job remains. Preserve concurrent local changes.
Prior owner record: Owner: Orchestrator; Updated: 2026-09-10; Notes: Accept frozen CI worker handoff and claim only Gate 4 for real no-build packaging reference-resolution correction. Gate 1 implementation is frozen and handed to final acceptance. Actual first pack b9e8e1bc02b0445388f82933ca6bd4c3 failed safely with NETSDK1085 in Roslyn because compiler package ResolveReferences attempted a reference build. Set BuildProjectReferences=false alongside NoBuild/NoRestore, verify wrapper regression and actual 28-package path; no project/source/build-identity edits. Direct dependency is installed SDK ResolveProjectReferences; required artifact tests/infrastructure/packaging/README.md. No package contract is blocked.

Prior CI worker handoff (preserved):
Prior owner record: Owner: Agent J (payload-path correction handed off/frozen; global acceptance Orchestrator); Updated: 2026-09-10; Notes: Narrow culture-satellite basename blocker corrected and locally verified. This supersedes the earlier basename-collision fail-closed mapping: each package now retains ordinal paths relative to captured TargetDir; every packaged DLL/PDB must match its exact relative path and SHA256 after stripping only lib/<framework>/ or analyzers/dotnet/cs/. No any-hash/basename fallback, no exclusion of packaged satellites, no relaxation of private dependency checks. Added realistic distinct cs/de/ja hashes for both Microsoft.CodeAnalysis.resources.dll and Microsoft.CodeAnalysis.CSharp.resources.dll alongside 24 private dependency DLLs and private PDB. Unbundled collisions and exact packaged satellites pass; swapped cultures, flattened satellites, changed private DLL/PDB, invalid roots/traversal/path aliases fail. `pwsh -NoProfile -File tests/infrastructure/packaging/Test-PackageArtifactManifest.ps1` passed 31 (test-results/package-artifact-tests/2a10e60ae87d4cca82cefa06ea490c4d); `pwsh -NoProfile -File tests/infrastructure/packaging/Test-ValidatedPackageArtifacts.ps1` passed 12 (test-results/package-wrapper-tests/ba6c0147b51646bdbe1139540f093aad). Wrapper tests use isolated temporary repositories/mutexes and stub native tools/layout validator; unchanged real provenance assertions/modules execute against fixture files. Preserved Orchestrator fixture additions nonCodeInputPaths/EmbeddedResource/Protobuf empty arrays. Changed only two packaging scripts, two packaging tests, dedicated tests/infrastructure/packaging/README.md and this Gate4 ownership/Notes line. Public archive manifest schema/inline download verifier/CI contracts unchanged. No main mutex acquisition, actual framework builds/restores/tests/packs, runtime source/targets/BuildProvenance edits or remote operations. Files frozen and returned; Orchestrator owns global-20260910-03 coverage and actual 28-package no-build packaging. In-flight remains for actual/global/hosted verification; this isolated correction does not prove those gates. Prior claim/evidence preserved: Reclaimed by explicit Orchestrator handoff for Invoke-ValidatedPackageArtifacts.ps1, PackageArtifactManifest.psm1 and isolated infrastructure packaging tests/docs only. Correct basename collisions from distinct culture satellite output paths while retaining exact packaged DLL/PDB-to-tested-path hashes including 24 private dependencies. No builds/restores/real tests/real packs, target/source/BuildProvenance changes, or main mutex acquisition while global-20260910-03 full coverage runs. Public CI/archive manifest contract remains unchanged; prior handoff evidence retained below, current path-collision regression verification pending. Prior handoff: F1/F3 local verification complete, status remains In-flight for final integrated/hosted gates. Reporting success footer clears only expected native exit leakage after all assertions; actual self-test suite under modeled GitHub pwsh epilogue passes, unexpected/missing failures remain nonzero. `pwsh -NoProfile -File tests/infrastructure/reporting/Test-ReportingProcessExit.ps1 -Configuration Release` passed 3 process regressions. `pwsh -NoProfile -File tests/infrastructure/packaging/Test-PackageArtifactManifest.ps1` passed 25 regressions (latest test-results/package-artifact-tests/523032d3b60846478b52c2856e3c346b), including real inline publish verifier equality/execution and both actual publish bodies with native network calls stubbed. `pwsh -NoProfile -File tests/infrastructure/packaging/Test-ValidatedPackageArtifacts.ps1` passed 7 regressions (test-results/package-wrapper-tests/f890fb2406f84e548ff4fdad6cdb4379): unchanged actual wrapper/F2 assertions/manifest modules in isolated fixture; Git/MSBuild/pack/archive-layout validator stubbed; 24 private dependency DLLs attested, stale inputs/unpaired coverage rejected before packing, pack failure/changed sources/extra archives/changed coverage export no publishable outputs. New wrapper serializes via repository mutex, asserts full tested Release build before/after explicit no-build/no-restore single-node pack, invokes existing Validate-Packages unchanged in a fresh raw directory, and creates separate exact manifest-bound upload directory. Per-package captured output inventories attest all DLL/PDB payloads including Generators private closure; conflicting same-basename hashes fail closed. GitHub job output anchors manifest SHA256, download verifier checks exact archives/global.json before SDK installation, publish enumerates only declared manifest packages. Package mutation fixtures stay in raw directory; Gate2-owned optional PackageDirectory integration consumed, no edits to its validator/module. Moved infrastructure self-tests (including Mendel provenance suite) before captured build. `test-results/ci-tools/actionlint.exe .github/workflows/publish.yml` and PyYAML-expanded composite piped to actionlint both passed; PyYAML 6.0.3 extraction plus PowerShell Parser parsed all 16 actual workflow/composite run blocks. No new framework coverage measurement; no runtime/package source/shared target changes, remote calls, deployment, commits or push. F2 belongs to Mendel; source packages remain frozen. Orchestrator must run fresh final build/full NoBuild coverage/report and `scripts/packaging/Invoke-ValidatedPackageArtifacts.ps1 -BuildDirectory <captured-build> -CoverageRunDirectory <paired-full-coverage> -Revision <HEAD>`; actual 28-package no-build pack/private closure proof still pending that run. Hosted Linux/artifact transfer/credentials/VS remain unverified. Historical readonly review .infra/yaml/quality-gate-review.md preserved unchanged. Prior claim and evidence retained: Explicit implementation claim: .github/workflows/publish.yml, .infra/yaml/framework-quality/action.yml, tests/infrastructure/reporting/Test-ReportingInfrastructure.ps1 and coordinated narrow package artifact manifest glue/regressions. Fix expected-native-exit leakage with modeled GitHub pwsh process regressions; enforce exact validated archive inventory for staging/upload/publish and reject/exclude extraneous archives. Gate2 Schrodinger coordination requested through Orchestrator before package glue; no package validator/metadata ownership assumed. F2 binary identity remains Mendel/Gate1; do not edit source-selection/coverage runners or Directory targets. Preserve independent review .infra/yaml/quality-gate-review.md unchanged as historical evidence. User reports current global Release 3617 unit + 15 integration passed, 28-package strict100 and report-v1 passed/issues0; not new Gate4 measurements. Local implementation/verification pending; no remote operations, commits/push or source-package changes. Prior bounded review/handoff preserved: READONLY semantic audit finished, findings in .infra/yaml/quality-gate-review.md. F1 P1: final expected reporting-host failure leaves LASTEXITCODE=1 and fails GitHub pwsh epilogue before coverage/pack; actual Test-Invocation AST extraction plus in-memory native/child-process probe proved assertion pass but modeled step exit 1. F2 P2: NoBuild run stamps current HEAD/build-path labels without binding reused test/framework DLL/PDB identities; source hashes do not prove tested binary/build-input provenance. F3 P2: reusable package output directory validated by expected filenames but upload/publish globs accept extra root archives; require fresh exact manifest bound to tested snapshot. Route remediation to Mendel only through Orchestrator. Read-only dependency/inventory command passed 35 projects/28 source libraries; no framework builds/tests/coverage/pack, shared infrastructure edits, hosted requests/settings/deployments, commits or push by reviewer. Earlier 43 structural/15 coverage checks remain prior evidence, not semantic proof. Selected reviewed hashes and exact locations recorded; Linux/VS/hosted execution, artifact transfer, credentials and final global gates unverified. Status stays In-flight for findings/remediation and Orchestrator acceptance. Only review document and this ownership/Notes line changed. Prior infrastructure handoff preserved: Local CI milestone implemented in .infra/yaml/framework-quality/action.yml, invoked by authoritative .github/workflows/publish.yml. PR/merge-queue/manual quality runs are read-only; main/tag push publishing depends on successful complete build/test/exact 100% per-package coverage/pack/validator gates and consumes same-run validated archives. Early two-test-project discovery, runtime zero-test rejection, warnings-as-errors, immutable action pins, retained failure artifacts, stable-tag/version check, and no Azure resource requirement documented. `test-results/ci-tools/actionlint.exe .github/workflows/publish.yml` and expanded composite lint passed; PyYAML 6.0.3 structural verification passed 43 checks; 10 embedded PowerShell blocks and 3 shared runner scripts parsed; `pwsh -NoProfile -File tests/infrastructure/coverage/Test-CoverageInfrastructure.ps1` passed 15 checks; benchmark MSBuild properties and Linux path pattern verified. Shared Microsoft.AspNetCore.TestHost 10.0.0 added for generator worker; mutex-serialized unit dependency restore passed without warnings. Framework coverage not remeasured by Gate 4 and no full suite rerun. Remains In-flight: Orchestrator owns first hosted execution, required-check/ruleset configuration, publish credentials/feed permissions, warning-free full build, complete suite/coverage, and final package snapshot. No deployment, publishing, commits, or repository settings changes performed.

- [x] Implement the executable quality composite action under `.infra/yaml/framework-quality/action.yml`, invoked by `.github/workflows/publish.yml` for PRs, merge queues, main/tag pushes, and manual runs.
- [x] Wire shared full-coverage execution and exact per-package 100% line/branch enforcement before packaging or publishing; no filters, test-source scopes, report-only flags, or allowed failures in CI.
- [x] Fail before building unless both centralized test projects are discovered; shared execution also rejects missing/zero-result TRX reports.
- [x] Document in `.infra/bicep/README.md` that no Azure resources or deployments are required for GitHub-hosted runners and the existing package feeds.
- [x] Document authoritative workflow/composite ownership, permissions, package versions, artifacts, related workflows, and Orchestrator's remaining hosted/global gates in `.infra/yaml/README.md`.

### Gate 5: Analyzer, Complexity, and Coverage Reporting

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: vc.Ifx.Roslyn.Reporting local package acceptance complete: exact Release 193/193 lines, 244/244 branches; deterministic report passes with zero issues; analyzer file-output boundary accepted. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Reporting worker (infrastructure); Updated: 2026-09-09; Notes: IMPLEMENTATION READY for vc.Ifx.Roslyn.Reporting net10.0/C#14.0, design-first versioned JSON/Markdown, SARIF/exact Coverlet facts, actual ordinary-method source metrics and explicit unknown/generated policies. Added 28th package, both test references, solution-listed non-packable command host, compiler fingerprint capture and same-run CI reporting. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Roslyn.Reporting -TestSourceScope Reporting -TestPackage vc.Ifx.Roslyn.Reporting -WarningsAsErrors` passed 9/9 tests; strict 229/229 lines and 244/244 branches, 100%; evidence test-results/coverage/vc.Ifx.Roslyn.Reporting/83965187fcd14149931c73851dda53c3/. Reporting infrastructure passed 8 checks; coverage infrastructure passed 15; actual SARIF/coverage host smoke passed; scoped package/symbol validation passed after privatizing analyzer build assets; expanded CI lint/structural and script parsing passed. Details/changed files: docs/reporting/verification.md. Direct task messaging unavailable: Orchestrator must relay documented IFX1100 metric contract to Nash and confirm compatibility. Orchestrator explicitly owns complete solution/full-suite/combined 28-package coverage, final all-package snapshot and hosted CI; none claimed proven, so In-flight. No publishing/settings actions, commits or package behavior edits outside explicit shared requests.

- [x] Select `vc.Ifx.Roslyn.Reporting`: net10.0 reporting library plus a separate non-packable command host.
- [x] Keep analyzers deterministic and side-effect-light. Analyzers calculate complexity and emit diagnostics without writing report files during IDE or compiler execution; the separate reporting host owns persistence. Accepted analyzer/reporting tests and paired final report verify this boundary.
- [x] Define and implement cyclomatic, nesting, physical method length and parameter count under `ifx-method-source-v1`; preserve unknown declarations and IFX1100-compatible nesting facts.
- [x] Document/test generated complexity exclusions; preserve pipeline coverage exclusions unchanged and keep test projects outside captured source inventory.
- [x] Use raw current-run Coverlet JSON and exact counts, not analyzer-derived or rounded coverage.
- [x] Capture compiler SARIF and source fingerprints through MSBuild; persist versioned reports through the serialized script host.
- [x] Produce deterministic schema-v1 JSON and Markdown, with explicit nulls and ordinal ordering; retain original SARIF artifacts.
- [x] Wire same-build/run reporting after coverage, including failed coverage, before packaging; hosted execution remains an Orchestrator gate.
- [x] Document local/scoped/full CI behavior, provenance checks and missing/partial evidence failures in docs/reporting.
- [x] Verify serialization, determinism, missing/malformed inputs, exclusions, cancellation and classification with strict 100% package tests and 8 host checks.

## Project Plans

### vc.Ifx.Abstractions

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 68/68 lines and 18/18 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent J (Abstractions worker); Updated: 2026-09-09; Notes: IMPLEMENTATION READY; public signatures STABLE for providers/proxy: requests, result factories/Match/Map/MapAsync, ServiceResultBase, ServiceBase<T>/Dispose(bool), and IClock retained. Success(null) consistently invokes success delegates, mapper failures preserve metadata, delegates/error arguments validated, cancellation propagates. Removed unnecessary base finalizer with deterministic-disposal rationale; logging retained as compatibility exception; no speculative contracts or package-metadata edits. Verification: `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Abstractions -Filter 'FullyQualifiedName~Tests.Abstractions|FullyQualifiedName~ServiceBaseTests' -ReportOnly` passed 28/28 tests; 95/95 lines, 18/18 branches, 100% methods. Fresh report strictly validated with Test-CoverageReport.ps1 (no ReportOnly), exit 0. Evidence: `test-results/coverage/vc.Ifx.Abstractions/cde87fa6abca4fc18cd2f20ecb8d9c14/`. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project src/vc.Ifx.Abstractions/vc.Ifx.Abstractions.csproj -NoRestore` passed 0 warnings/errors. Legacy regression `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Filter FullyQualifiedName~FrameworkResult -NoBuild` passed 25/27; exactly two old null-success assertions at FrameworkResultTests.cs:171 and :282 need orchestrator-owned migration (outside assigned test files); evidence test-results/tests/vc.Ifx.UnitTests/988d079585374b48a63881adbfa9c056/tests.trx. In-flight for that migration and global zero-warning solution/full-suite/coverage/package gates; final verification handed to Orchestrator. Transient KeyVault build failures resolved for targeted run. Shared branch is again 2020-09-09; no branch edits, commits, or pushes. Return before next Pipeline assignment.

- [x] Audit all abstractions for minimal framework contracts.
- [x] Audit implementation coupling; retain ServiceBase<T> and logging as the explicitly authorized, documented compatibility exception.
- [x] Freeze existing result/request/IClock contracts and diagnostic access through ILogger<T>; no speculative correlation/options contracts added, per assigned scope.
- [x] Add 100% tests for existing contract defaults, reference identity, validation, null handling, cancellation, and disposal; no record conversion introduced.
- [x] Verify no provider-specific package references remain.

### vc.Ifx.Primitives

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 300/300 lines and 196/196 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (final integration); Updated: 2026-09-09; Notes: IMPLEMENTATION READY; contracts stable and documented in package README. Corrected model binding invalid-input exceptions into safe model-state errors, invariant EntityId formatting, explicit unsupported JSON key failures, and EF null guard. Raw constructor/parse/EF/JSON default-key compatibility retained; EF/ASP.NET dependencies documented as migration exception. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope Primitives -TestPackage vc.Ifx.Primitives -CoveragePackage vc.Ifx.Primitives -Filter FullyQualifiedName~Primitives` passed 376/376 tests, 403/403 lines, 196/196 branches, strict gate, no warnings. Evidence test-results/coverage/vc.Ifx.Primitives/20868752736d4279bd5e812d8b3a35bf/summary.json. Global build/full suite/final pack remain pending. Baseline month extension failures are outside this package, reserved for aggregator owner.

- [x] Review entity IDs, value objects, JSON converters, EF converters, and model binding.
- [x] Lock public semantics for equality, parsing, serialization, and conversion failures.
- [x] Separate ASP.NET Core and EF concerns if package dependencies are too broad. Retain existing integration namespaces/dependencies as explicit compatibility exception; no duplicate primitive types.
- [x] Add 100% tests for all primitive construction, formatting, serialization, EF conversion, and model binding paths.

### vc.Ifx.Storage.Abstractions

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 55/55 lines and 14/14 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Storage abstractions worker; Updated: 2026-09-09; Notes: IMPLEMENTATION READY; final global verification explicitly handed to Orchestrator; remain In-flight until global gates are proven. Public API frozen in src/vc.Ifx.Storage.Abstractions/README.md: existing IStorageProvider and positional StorageImplementation unchanged; optional IObjectStorageProvider exposes Capabilities, OpenReadAsync(object request)->Task<Stream>, WriteAsync(write request)->Task<metadata>, GetMetadataAsync(object request)->Task<metadata?>, DeleteAsync(object request)->Task (idempotent; no atomic existence result), ListAsync(list request)->IAsyncEnumerable<metadata>, each with optional CancellationToken. README records exact types, failures/cancellation/stream ownership, and real local/FTP/blob metadata mappings; unsupported facts are null and capabilities require provider proof. Legacy FileInfo/DirectoryInfo signatures are a documented compatibility exception; providers adopt the new interface in separate assignments, no SDK wrappers required. Validation and protected read-only registration view implemented, ordinal/replacement compatibility preserved. `dotnet build src/vc.Ifx.Storage.Abstractions/vc.Ifx.Storage.Abstractions.csproj --no-restore -m:1 -p:BuildInParallel=false -v:minimal` passed, 0 warnings/errors; package archive verified README/XML docs/MIT/repository/no external dependencies. `dotnet test tests/unit/Ifx.UnitTests/Ifx.UnitTests.csproj --no-restore --filter 'FullyQualifiedName~Storage.Abstractions|FullyQualifiedName~StorageFactoryOptionsTests|FullyQualifiedName~StorageImplementationTests' -m:1 -p:BuildInParallel=false -p:OutputPath=bin/StorageAbstractions/ -p:IntermediateOutputPath=obj/StorageAbstractions/ -p:CollectCoverage=true -p:IfxCoveragePackage=vc.Ifx.Storage.Abstractions -p:CoverletOutput=<repo>/artifacts/coverage/storage-abstractions/ -v:minimal` passed 67/67 tests, 100% line/branch/method coverage with threshold enforcement; reports artifacts/coverage/storage-abstractions/coverage.{json,opencover.xml}. Shared-output MSB3027 locks were avoided using isolated output directories. Remaining Orchestrator gates: coordinated full solution zero-warning build, full suite, aggregate coverage/packaging/CI verification; earlier dependency rebuild observed unrelated Analyzers IDE0161/RS2001 and CodeFixes IDE0161/CS1574 warnings. No provider claimed; return for next assignment.

- [x] Define storage interfaces, request/response records, metadata records, and provider capabilities.
- [x] Ensure new object abstractions do not depend on local file, FTP, or Azure SDK types; retain legacy FileInfo/DirectoryInfo overloads as the documented compatibility exception.
- [x] Define cancellation and failure semantics.
- [x] Add 100% tests for options validation, DTO equality, and default contract behavior.

### vc.Ifx.Storage.Local

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 147/147 lines and 40/40 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Storage local worker; Updated: 2026-09-09; Notes: IMPLEMENTATION READY; final global verification explicitly handed to Orchestrator; remain In-flight until global gates pass. Implements IObjectStorageProvider alongside unchanged legacy signatures; LocalStorageProvider(LocalStorageOptions, ILogger) captures validated absolute RootPath for object operations only, logger-only constructor retained. Real filesystem tests prove FileMode.CreateNew contention (one winner), stream ownership/disposal on success/failure/cancellation, partial writes, metadata, ordinal prefix listing, lexical path validation, and native DI constructor selection. README documents legacy unscoped paths, OS cancellation limits, case sensitivity, and no symlink/junction sandbox claim. Exact enforced command `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope Storage/Local -TestPackage vc.Ifx.Storage.Local -CoveragePackage vc.Ifx.Storage.Local -Filter FullyQualifiedName~Storage.Local` passed 48/48 tests, 211/211 lines (100%), 40/40 branches (100%), 100% methods; strict gate Passed, no skips. Evidence: test-results/coverage/vc.Ifx.Storage.Local/030fa348d1e447708035c08516cddf14/summary.json and vc.Ifx.UnitTests/coverage.opencover.xml/tests.trx beneath that run. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project src/vc.Ifx.Storage.Local/vc.Ifx.Storage.Local.csproj -NoRestore` passed 0 warnings/errors. Scoped verification builds only the selected package and inward dependencies; unrelated transient KeyVault build/test errors were bypassed without editing their code. Orchestrator owns full-suite, solution zero-warning, combined coverage, packaging refresh/CI gates and the already-reported aggregator AddNamedLocalStorage unkeyed options/root-isolation issue. No aggregator/shared build files edited, no FTP claim; return for next sequential provider assignment.

- [x] Implement local storage strictly behind storage abstractions.
- [x] Normalize path validation and idempotent delete behavior.
- [x] Add deterministic temporary filesystem tests.
- [x] Add 100% tests for read, write, exists, list, delete, metadata, invalid paths, cancellation, and concurrency.

### vc.Ifx.Storage.Ftp

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 225/225 lines and 124/124 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Storage FTP worker; Updated: 2026-09-09; Notes: IMPLEMENTATION READY; final verification explicitly handed off to Orchestrator. Preserved legacy constructor/interface signatures and added IObjectStorageProvider using FluentFTP's existing IAsyncFtpClient factory seam, not a duplicate wrapper. Verified FluentFTP 53.0.2 shipped APIs and NuGet source commit 074f222240ad8e1db7768697db0a4d0a6c3a92cf. Frozen semantics: slash-relative object keys under RootPath (default /), operation-owned clients, buffered current-position/caller-owned streams, object binary mode, no atomic CreateOnly, only known size/UTC metadata and no invented content type/version, SDK-owned recovery without Polly stacking. README records required parseable STAT path listings, ambiguous 550 as errors, lexical root/security limitations, legacy path hardening, and memory costs. Strict command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope Storage/Ftp -TestPackage vc.Ifx.Storage.Ftp -CoveragePackage vc.Ifx.Storage.Ftp -Filter FullyQualifiedName~Storage.Ftp. Result: 39/39 tests passed, no skips; 278/278 lines, 124/124 branches, 100% methods; summary test-results/coverage/vc.Ifx.Storage.Ftp/e8af4155d5ae4c47bf795da35698b25f/summary.json. Scoped build/test emitted no compiler warnings; git diff --check passed (CRLF notices only). No aggregator/shared build files edited by this worker; infrastructure csproj changes preserved. Live-server interoperability, full-suite/Release/package validation and repository-wide warning/security/global gates remain Orchestrator-owned; In-flight until proven. Returning for next provider assignment; Azure.Blobs not claimed.

- [x] Wrap FluentFTP behind a testable client abstraction.
- [x] Validate connection, credential, timeout, and path options.
- [x] Avoid live network dependency in unit tests.
- [x] Add 100% tests with fake FTP client for all success, failure, retry, cancellation, and disposal paths.

### vc.Ifx.Storage.Azure.Blobs

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 207/207 lines and 114/114 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Storage Blob worker; Updated: 2026-09-09; Notes: IMPLEMENTATION READY; final verification explicitly handed off to Orchestrator. Legacy interface/constructor signatures retained; IObjectStorageProvider uses directly injected virtual BlobContainerClient/BlobClient (no duplicate adapter interfaces). Frozen semantics: exact container-relative blob keys, stored length/content type/last-modified/opaque ETag, upload-response-only write metadata, atomic If-None-Match:* create-only without preflight, current-position/nonseekable caller-owned streams, streaming download, paged ordinal-prefix listing, exact BlobNotFound/ContainerNotFound classification, SDK-only retries. Construction is network-free; optional private container creation deferred to writes; README documents DefaultAzureCredential naming compatibility, options, virtual markers/nonrecursive safety, snapshot/lease limits, SDK-stream errors and ambiguous write outcomes. Verified Azure.Storage.Blobs 12.26.0 shipped APIs/source and real SDK via in-memory HTTP transport (conditional header, one simulated concurrent create winner, ownership, pending cancellation); no live Azure/emulator. Strict command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope Storage/Azure/Blobs -TestPackage vc.Ifx.Storage.Azure.Blobs -CoveragePackage vc.Ifx.Storage.Azure.Blobs -Filter FullyQualifiedName~Storage.Azure.Blobs. Result: 32/32 passed, no skips; 262/262 lines, 114/114 branches, 100% methods; test-results/coverage/vc.Ifx.Storage.Azure.Blobs/ebbf9f25fcd041cca1846a3814126445/summary.json. Scoped build/test emitted no compiler warnings; git diff --check passed (CRLF notices only). No shared/aggregator/csproj edits by this worker; existing infrastructure metadata changes preserved. Full-suite/zero-warning solution/Release/repack/global security and live-environment integration gates remain Orchestrator-owned; keep In-flight until proven. Returning after this package only; Agent C owns DataTables and aggregator named-local-root fix remains Orchestrator-owned.

- [x] Wrap Azure Blob SDK behind adapter interfaces.
- [x] Validate account, container, credential, retry, and naming options.
- [x] Define behavior for missing blob/container and conditional writes.
- [x] Add 100% tests with fake Azure adapters for all read, write, list, delete, metadata, error, retry, and cancellation paths.

### vc.Ifx.Secrets.Abstractions

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 17/17 lines and 2/2 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent C (implementation ready; final verification handed to Orchestrator); Updated: 2026-09-09; Notes: CONTRACT FROZEN: existing GetAsync/GetMultipleAsync signatures; null means unavailable, empty values preserved, versions provider-owned, default batch sequential/ordinal/last duplicate wins with delegated cancellation and propagated failures; null provider unchanged. KeyVaultOptions already lives here: preserve passive BCL-only type identity/defaults/setters; namespace/path is not SDK coupling, provider-stage validation/relocation review deferred (a forwarder to Key Vault would add an outward dependency). Verified `dotnet build src/vc.Ifx.Secrets.Abstractions/vc.Ifx.Secrets.Abstractions.csproj --no-restore -m:1 -p:BuildInParallel=false -warnaserror -p:NoWarn= -v:minimal`: 0 warnings/errors. Verified `dotnet test tests/unit/Ifx.UnitTests/Ifx.UnitTests.csproj --no-restore --filter FullyQualifiedName~Secrets.Abstractions -m:1 -p:BuildInParallel=false -p:CustomAfterMicrosoftCommonTargets=<repo>/tests/unit/Ifx.UnitTests/Secrets/Abstractions/Secrets.Abstractions.Verification.targets -p:IntermediateOutputPath=obj/secrets-abstractions/ -p:OutputPath=bin/secrets-abstractions/ -p:GeneratePackageOnBuild=false -p:CollectCoverage=true -p:IfxCoveragePackage=vc.Ifx.Secrets.Abstractions -p:CoverletOutput=<repo>/artifacts/coverage/secrets-abstractions/ -v:minimal`: 26/26 passed; measured 100% line/branch/method, including options, artifacts/coverage/secrets-abstractions/coverage.opencover.xml. net10.0/C# 14.0; package README/metadata verified. Remains In-flight only for Orchestrator's final global build/full-suite/consumer integration gates; unscoped test attempt stopped before tests on then-missing Storage README (NU5019) and WebApi types (CS0234/CS0246), plus unrelated analyzer/code-fix warnings. No shared configuration or provider implementation edited; returning for next assignment.

- [x] Define secret provider contracts and result semantics.
- [x] Keep abstractions free of configuration and Key Vault packages.
- [x] Define missing-secret, empty-secret, and secret-version behavior.
- [x] Add 100% tests for DTOs, option validation, and null object behavior. No new DTOs; legacy passive option setters deliberately retain provider-owned validation, documented and tested.

### vc.Ifx.Secrets.Local

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 27/27 lines and 10/10 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent C (implementation ready; final verification handed to Orchestrator); Updated: 2026-09-09; Notes: CONTRACT STABLE: preserved public IConfiguration/KeyVaultOptions constructor and prefixed/direct/exact-environment precedence, null fallback and empty-value preservation. Validated hierarchical names and mutable prefix; no normalization, no cache, live configuration/reload/removal and environment changes visible; cancellation before access and after each synchronous read. Malformed/whitespace-only paths and ignored cancellation deliberately corrected and documented. No local options type or provider cycle added. Verified `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Secrets.Local -Filter FullyQualifiedName~Secrets.Local`: shared test project compiled, 54/54 passed, 100% line (39/39), branch (10/10), method coverage, evidence `test-results/coverage/vc.Ifx.Secrets.Local/5a9033b2c9f840ba924d2b09c94c2143/vc.Ifx.UnitTests/coverage.opencover.xml`; wrapper serialized build/test with -m:1 -p:BuildInParallel=false. Fixed all 10 CS1674 test disposal errors and README example before successful run. README and legacy/new tests complete; no shared configuration, packaging csproj, or KeyVault provider edits. Removed unused local verification filter; use centralized wrapper. Remains In-flight for Orchestrator's final solution/full-suite gates and metadata owner's package refresh; ready for KeyVault assignment.

- [x] Implement configuration-backed secret retrieval.
- [x] Validate section names, key normalization, and reload behavior.
- [x] Add 100% tests with in-memory configuration for found, missing, empty, invalid, and hierarchical keys.

### vc.Ifx.Secrets.Azure.KeyVault

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 129/129 lines and 78/78 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent C (implementation ready; final verification handed to Orchestrator); Updated: 2026-09-09; Notes: CONTRACT FROZEN: legacy constructors/options/registration preserved; additive TimeProvider constructor and unambiguous GetAsync(name, version, token) overload. SDK virtual SecretClient is the test seam; no wrapper, live Azure, or Polly layer. Explicit UseLocalSecrets alone selects local; missing URI is invalid. Only 404 returns null; other failures/cancellation propagate; disabled/expired/future/malformed secrets fail. Validated mode/URI/name/version/TTL/SDK retries, instance/name/version-isolated cache capped by secret expiry, non-cancelable same-key misses coalesced, cancelable calls forward independent SDK tokens. README documents deliberate compatibility corrections and passive SecretOptions. Enforced `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Secrets.Azure.KeyVault -Filter FullyQualifiedName~Secrets.AzureKeyVault`: 75/75 passed; 100% line 172/172, branch 78/78, method; evidence `test-results/coverage/vc.Ifx.Secrets.Azure.KeyVault/0245b5693c5c4d5388c67aaf9f992407/vc.Ifx.UnitTests/coverage.opencover.xml`. Serialized `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project src/vc.Ifx.Secrets.Azure.KeyVault/vc.Ifx.Secrets.Azure.KeyVault.csproj -NoRestore`: 0 warnings/errors. Both use -m:1 -p:BuildInParallel=false. Remains In-flight for Orchestrator solution/full-suite gates and metadata-owner package refresh; unrelated analyzer/code-fix IDE0161/RS2001/CS1574 warnings observed during full shared test-project compilation. No shared configuration, packaging csproj, Abstractions, or Local source edited in this stage.

- [x] Wrap Key Vault SDK behind a testable adapter. Per user direction, use the SDK virtual SecretClient directly without an additional wrapper.
- [x] Validate vault URI, credential mode, cache, retry, and version options.
- [x] Define fallback behavior to local secrets if retained.
- [x] Add 100% tests with fake Key Vault adapter for caching, misses, disabled secrets, failures, retry, cancellation, and options validation. SDK client fakes and an in-memory HTTP handler verify provider behavior and actual SDK retry counts.

### vc.Ifx.Storage.Azure.Tables

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 218/218 lines and 98/98 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (final integration; implementation Agent C/Kuhn after explicit Agent J handoff); Updated: 2026-09-09; Notes: IMPLEMENTATION READY; retained J's provider/options/README and completed tests. ITableStorageProvider signatures stable; virtual SDK clients, lazy serialized initialization, all-page escaped queries, conditional ETags and atomic validated batches. Fixed trailing-newline table names, empty ETag interpretation, semaphore disposal and post-SDK/stream cancellation. Strict serialized command `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Storage.Azure.Tables -TestSourceScope Data/AzureTables -TestPackage vc.Ifx.Storage.Azure.Tables -Filter FullyQualifiedName~Data.AzureTables -WarningsAsErrors` passed 25/25 tests with 100% line 281/281, branch 98/98, method; evidence `test-results/coverage/vc.Ifx.Storage.Azure.Tables/31e7f1544a6c4db6b3a8e2fe3236d64f/vc.Ifx.UnitTests/coverage.opencover.xml`. Strict package/test build clean; SDK owns retries; no live Azure or emulator. Scope source/tests Data/AzureTables/README only; no shared refs or metadata changes. Remains In-flight for Orchestrator final solution/full-suite/integration and metadata-owner package refresh; worker released to Queues.

- [x] Wrap Azure Tables SDK behind adapter interfaces. SDK virtual clients are the seam; no redundant wrapper.
- [x] Define table, partition, row key, paging, and concurrency behavior.
- [x] Validate options and entity mapping rules.
- [x] Add 100% tests with fake table adapter for CRUD, query, paging, conflicts, missing rows, and cancellation.

### vc.Ifx.Messaging.Azure.Queues

Status: [ ] Ready [ ] In-flight [x] Blocked [ ] Complete
Owner: Copilot; Updated: 2026-09-14; Notes: Ifx.Messaging.Azure.Queues rename/path updates are applied and the renamed project builds in Release with zero warnings/errors. Consumer verification is blocked by pre-existing dependency graph failures outside this package: Ifx.Storage pulls Ifx.Storage.Azure.Tables, which fails on missing ComponentBase<> during project-reference build, and Ifx.UnitTests restore fails with an existing _GenerateRestoreProjectPathWalk cycle under Ifx.Secrets.Local.
Prior owner record: Owner: Orchestrator (final integration; implementation Agent C/Kuhn); Updated: 2026-09-09; Notes: IMPLEMENTATION READY. Frozen legacy interface/constructor; additive borrowed QueueClient and receipt-returning update APIs. Correct SDK Base64 wiring, UTF-8/encoded payload limits, TTL -1, visibility/pop receipts, lazy single-flight creation, cancellation/disposal, and SDK-only bounded retries; failures never acknowledged or swallowed. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Messaging.Azure.Queues -TestSourceScope Messaging/AzureQueues -TestPackage vc.Ifx.Messaging.Azure.Queues -Filter FullyQualifiedName~Messaging.AzureQueues -WarningsAsErrors` passed 17/17 tests, 248/248 lines, 72/72 branches (100% methods), exit 0. Evidence: test-results/coverage/vc.Ifx.Messaging.Azure.Queues/0182bec1f2dc45b3acf54858ef43bea5/vc.Ifx.UnitTests/coverage.opencover.xml. Virtual SDK clients and real SDK in-memory transport only, no live Azure; no metadata/shared refs changed. Explicitly hand off final solution/full-suite/package verification to Orchestrator; retain In-flight until global gates proven. Worker released; ask user before claiming Proxy.Http.

- [x] Isolate Azure Queue transport behind existing provider interface and SDK virtual QueueClient seam; no redundant wrapper per accepted contract.
- [x] Define message encoding, visibility timeout, poison handling, and delete semantics.
- [x] Validate queue naming, credential, retry, and payload options.
- [x] Add 100% tests with fake SDK clients and in-memory HTTP transport for send, receive, peek, delete, update, empty queue, encoding, failures, and cancellation.

### vc.Ifx.Filtering

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Copilot CLI; Updated: 2026-10-14; Notes: Merged Filtering.Abstractions source into Ifx.Filtering, preserving namespaces and current Filtering edits. `pwsh -NoProfile -File scripts\Invoke-FrameworkTests.ps1 -TestSourceScope Filtering -Configuration Release -WarningsAsErrors` compiled Ifx.Filtering but failed before tests because current untracked Ifx.Primitives converter files cannot resolve ValueConverter<,>, EntityIdentifier<,>, and PropertyBuilder<>. Tests run: 0; coverage: not measured. Dependency validator remains blocked by absent docs\docs.csproj.
Prior owner record: Owner: Orchestrator (final integration); Updated: 2026-09-10; Notes: IMPLEMENTATION READY after independent finding F1 repair: TimeOnly round-trip formatting preserves seconds/fractional ticks in supported membership and collection Contains, including nullable values and JSON. New regression failed before fix (2600a53caad24de7a1e718c9d0f5dd14), passed after (b7ffc55d0a4f4c73875231c60f4894b2). Strict `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Filtering -TestSourceScope Filtering -Filter FullyQualifiedName~Filtering -WarningsAsErrors` passed 86/86 (includes four EF consumer cases), 357/357 lines and 354/354 branches; 59d0f9849c0b445993ae51def829e1eb. Querying strict consumer rerun: 110/110, 323/323 lines and 156/156 branches, 5db3e65db1004c6aa9daaaf79c08bce7. EF strict consumer rerun: 4/4, 14/14 lines and 4/4 branches, 8b6981c89bc6411ab27c23943e64ab5d. Both consumer runs used TestSourceScope/TestPackage plus CoveragePackage and WarningsAsErrors. Contracts and generated exclusions unchanged; source/README/contract/tests updated. Global stable-snapshot integration and final package refresh remain open; implementation returned to integration queue.

- [x] Lock filter AST records and operator semantics.
- [x] Fix expression translation for nested collection predicates.
- [x] Validate unsupported expressions with clear exceptions.
- [x] Add 100% tests for comparison, string, collection, group, negation, constants, captured variables, invalid expressions, and serialization compatibility.

### vc.Ifx.Filtering.EntityFrameworkCore

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 9/9 lines and 4/4 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (final integration); Updated: 2026-09-09; Notes: IMPLEMENTATION READY; removed divergent internal builder and reuse stable core FilterExpression.Create<T>. Compatible context constructor validated, IQueryable provider preserved, invalid filters fail before execution. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope Filtering/EntityFrameworkCore -TestPackage vc.Ifx.Filtering.EntityFrameworkCore -CoveragePackage vc.Ifx.Filtering.EntityFrameworkCore -Filter FullyQualifiedName~Filtering.EntityFrameworkCore` passed 4/4 tests with EF InMemory and real SQLite, 14/14 lines and 4/4 branches; evidence test-results/coverage/vc.Ifx.Filtering.EntityFrameworkCore/dbc52197f3bc4cfe878178d73d3eae12/summary.json. Global suite/final package verification remain; isolated run avoided KeyVault mid-edit compilation. Implementation handed to integration queue.

- [x] Keep EF-specific expression execution out of core filtering.
- [x] Validate operator translation to EF-compatible expressions.
- [x] Add in-memory EF tests for query semantics.
- [x] Add 100% tests for supported operators, unsupported operators, null values, collections, paging, and projection interactions.

### vc.Ifx.Querying

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 243/243 lines and 156/156 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (final integration); Updated: 2026-09-09; Notes: IMPLEMENTATION READY; stable QueryFilter compatibility and new immutable QuerySpec, real embedded v1 schema, strict shared JSON reader, full operator rehydration using stable Filtering dependency. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope Querying -TestPackage vc.Ifx.Querying -CoveragePackage vc.Ifx.Querying -Filter FullyQualifiedName~Querying` passed 110/110 tests, 323/323 lines and 156/156 branches, evidence test-results/coverage/vc.Ifx.Querying/dc028f14b3b347e5b0476b6f9d04a1d3/summary.json. Scoped build 0 warnings/errors including SQLite query-shape tests. Global suite and final packaging pending; next local workstream Primitives.

- [x] Fix embedded schema resource naming and loading.
- [x] Lock query filter JSON schema and serializer behavior.
- [x] Define rehydration failure semantics.
- [x] Add 100% tests for serialization, deserialization, schema access, validation, malformed payloads, unknown operators, and versioning.

### vc.Ifx.Pipeline

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Copilot CLI; Updated: 2026-10-14; Notes: Removed unused Logging and Polly package references from Ifx.Pipeline after source audit. The Filtering-scoped wrapper command above compiled Ifx.Pipeline, but the suite stopped in current Ifx.Primitives edits before tests. Pipeline tests and coverage: not measured; remain In-flight pending isolated tests and global gates.
Prior owner record: Owner: Agent J (Pipeline worker); Updated: 2026-09-09; Notes: Package source/README and tests/Pipeline implemented; no shared infrastructure/project metadata edits by this worker. Direct contracts locally owned/stable, dependencies unchanged. Existing no-token invoker/interceptor/local/remote/cache/auth methods and handler ct signature retained; required-token overloads/default interface bridges preserve gRPC/Observability source compatibility. Built-ins propagate tokens; legacy adapters only precheck until overridden. README written first; deterministic registration order, correlation isolation, live validated routing, cache/auth/trace/metrics/failure semantics and migration documented. Polly 8 ResiliencePipeline supported beside legacy AsyncPolicy, one policy only, duplicate built-in resilience rejected; retry is explicitly replay-safe opt-in, cancellation/permanent failures not retried. Strict serialized command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Pipeline -TestSourceScope Pipeline -TestPackage vc.Ifx.Pipeline -Filter FullyQualifiedName~Tests.Pipeline -WarningsAsErrors. Passed 33/33; measured 314/314 lines, 92/92 branches (100%), no package exclusions added; evidence test-results/coverage/vc.Ifx.Pipeline/292ab125e54744308434cc6310e17e3a/summary.json and vc.Ifx.UnitTests/tests.trx. Wrapper -BuildOnly -Project src/vc.Ifx.Pipeline.Grpc/vc.Ifx.Pipeline.Grpc.csproj -NoRestore -WarningsAsErrors and equivalent Observability build passed unchanged, zero warnings/errors. Integration request: gRPC override new token overload and forward to calls; Observability prove End/Dispose idempotence and updated metric semantics. In-flight for consumer integration and global build/test/packaging/release gates; no whole-solution check. First-step legacy FrameworkResult null-success assertions migrated and verified 27/27 via wrapper -Filter FullyQualifiedName~FrameworkResult; evidence test-results/tests/vc.Ifx.UnitTests/cfa1f6ca67af4f3dba7b86e33c77947a/tests.trx.

- [x] Lock request, handler, interceptor, dispatcher, resolver, cache, tracing, and metrics contracts.
- [x] Verify interceptor ordering and failure propagation.
- [x] Validate local dispatch and endpoint resolution behavior.
- [x] Add 100% tests for successful calls, failed calls, cancellation, ordering, caching, tracing, metrics, auth, logging, and retry behavior.

### vc.Ifx.Pipeline.Grpc

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 46/46 lines and 18/18 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent J (Pipeline.Grpc worker); Updated: 2026-09-09; Notes: Implementation ready after corrected assignment; own package source/README and tests/PipelineGrpc only. Direct Pipeline contracts and protobuf/gRPC dependencies unchanged; old dispatcher/client signatures and protobuf wire/global generated names retained. Added token overloads, borrowed generated-client/factory seam, configurable owned channels, endpoint validation, caller-cancellation normalization, unary call/channel cleanup; no new retry layer. README written first. Strict serialized command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Pipeline.Grpc -TestSourceScope PipelineGrpc -TestPackage vc.Ifx.Pipeline.Grpc -Filter FullyQualifiedName~Tests.PipelineGrpc -WarningsAsErrors. Passed 12/12, measured 53/53 lines and 18/18 branches (100%); evidence test-results/coverage/vc.Ifx.Pipeline.Grpc/efef7400610c4b3f825f9ac7e30e9c72/summary.json and vc.Ifx.UnitTests/tests.trx. Network-free tests include fake generated clients, real protobuf framing over in-memory HTTP, and PipelineInvoker in-flight cancellation. Coverage JSON confirms both handwritten adapter files included; shared obj/generated exclusions unchanged, generated files untouched. Infrastructure request: remove redundant project-wide CS8981 NoWarn (both generated files already scope 8981 via pragmas) and recheck; no project/shared metadata edits by this worker. In-flight for this warning-boundary cleanup and orchestrator consumer/full-suite/packaging/release integration; no whole-solution or live endpoint checks. Accidental Tables edits preserved and handed to Agent C/Kuhn, with exact file list in its section and direct message; no further Tables ownership.

- [x] Isolate generated gRPC code and suppress generated warnings only at generated boundaries. Reconciled 2026-09-10: package-wide CS8981 NoWarn is removed; generated obj files own pragmas. Recorded strict evidence: 12 tests, 53/53 lines, 18/18 branches; no handwritten exclusions.
- [x] Validate serializer and gRPC dispatcher contracts.
- [x] Avoid network-bound unit tests.
- [x] Add 100% tests around adapters, request mapping, response mapping, failures, cancellation, and generated-code exclusions.

### vc.Ifx.Observability

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 61/61 lines and 16/16 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent J (Observability worker); Updated: 2026-09-09; Notes: Implementation ready in source/README and tests/Observability only. Direct Pipeline dependency and ITracer/ISpan/IMetrics contracts unchanged; no shared/project metadata edits or new references. README first. Preserved default source/meter names and parameterless constructors; added borrowed ActivitySource/Meter injection. Owned spans atomically End/Dispose once, preserve caller activities and ambient context, and map Pipeline tags to Activity status; no duplicate events. Instruments are lazy per meter/name/kind across labels/instances/concurrent first use, emitting one measurement per call. Listener failures propagate; README documents unreturned-activity cleanup on SDK start callback failure and cached instrument-publication failure. Strict command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Observability -TestSourceScope Observability -TestPackage vc.Ifx.Observability -Filter FullyQualifiedName~Tests.Observability -WarningsAsErrors. Passed 19/19; measured 70/70 lines and 16/16 branches (100%), both handwritten files included, no exclusions added. Evidence test-results/coverage/vc.Ifx.Observability/a0ef05be9bfc4d559725313b4fc35608/summary.json and vc.Ifx.UnitTests/tests.trx. Tests prove nested/concurrent async activity flow, caller ownership, idempotent cleanup, sampler/no-listener behavior, exact metric/log counts, and DI-resolved Pipeline success/failure/cancellation. In-flight for orchestrator full-suite/solution/packaging/release gates; no whole-solution or exporter/network checks. gRPC suppression remains infrastructure-owned and untouched.

- [x] Define trace, metric, and log event contracts.
- [x] Keep observability independent from concrete hosting.
- [x] Verify no silent exception swallowing unless documented.
- [x] Add 100% tests with fake activity/metric sinks for success, failure, tags, durations, nested spans, and no-op behavior.

### vc.Ifx.Proxy

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Copilot CLI; Updated: 2026-10-14; Notes: Merged interceptor authorization abstractions into Proxy.Abstractions and pruned unused Proxy dependencies after source audit. `pwsh -NoProfile -File scripts\Invoke-FrameworkTests.ps1 -Project src\Ifx\Ifx.Proxy.Interceptor\Ifx.Proxy.Interceptor.csproj -BuildOnly -Configuration Release -WarningsAsErrors` passed with zero warnings/errors; the Filtering-scoped test run compiled Ifx.Proxy as well. Proxy tests and coverage: not measured; remain In-flight pending isolated tests and global gates.
Implementation handoff: 2026-09-09, Orchestrator explicitly transfers all remaining Proxy source/README/tests ownership to Kuhn. Last whole-module run: 421 passing tests, 1382/2319 lines and 395/710 branches (partial), test-results/coverage/vc.Ifx.Proxy/d0628412c8434e4187e8cc60a8930138. Subsequent local configuration (5), outbound authentication (6), and authentication value/conversion (3) tests passed. AuthenticationValueContractTests evidence: test-results/tests/vc.Ifx.UnitTests/8197bd691e654e23bef0e56f42b40959/tests.trx. No source changes after handoff by Orchestrator; worker must claim Owner below, finish whole-module correctness/coverage, and coordinate adapter contracts. Global verification remains Orchestrator.
Prior owner record: Owner: Agent C/Kuhn; Updated: 2026-09-10; Notes: IMPLEMENTATION READY; final verification explicitly handed off to Orchestrator. Strict serialized command `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Proxy -TestSourceScope Proxy -TestPackage vc.Ifx.Proxy -Filter FullyQualifiedName~Tests.Proxy. -WarningsAsErrors` passed 463 tests, zero skips/warnings, entire compiled module 2294/2294 lines and 692/692 branches (100%); evidence test-results/coverage/vc.Ifx.Proxy/9dd7e51162384aa586c68073ef9dd05d/summary.json. No handwritten coverage exclusions added. Existing public signatures and Orchestrator fixes preserved. Added canonical IProxyAuthorizationPolicy bridge for every legacy authorization registration with actual DI pipeline allow/deny/cancellation tests; Jason confirms canonical/legacy adapter enforcement. Completed Azure root reload/disposal and offline factory seam, strict Azure registration validation, correlation async-flow restoration, case-insensitive headers/Cache-Control, cache DI/custom-key behavior and explicit passive/distributed compatibility semantics, telemetry/security/null-model/token/remaining policy coverage. Removed dead audit helpers and redundant expiry checks. Azure.Identity/AppConfiguration retained for approved 1.x compatibility; minimum footprint and future versioned extraction documented, no type moves/providers/domain library. Thread-safe caller-owned legacy fixture writes retain assertions/counts. Legacy invalid-options test now asserts exact ArgumentException and ParamName=options, verified `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Filter FullyQualifiedName~AuthenticationServiceCollectionExtensionsTests -Configuration Release -WarningsAsErrors`: 8/8 pass, zero warnings, test-results/tests/vc.Ifx.UnitTests/41dc673d374949c0bfe24b837eb3a566/tests.trx. Remaining global gates owned by Orchestrator: combined legacy/full-suite rerun after handoff, adapter integration/security review, warning-free solution build/final pack. Existing excluded Proxies prototype remains documented compatibility archive, not supported compiled types. Keep In-flight pending those global criteria. No adapter or shared metadata edits by this worker.

- [x] Lock proxy context, pipeline, transport, response, options, and interceptor contracts. Existing README and accepted owner handoff record frozen public identity.
- [x] Fix interceptor ordering, caching behavior, correlation setter semantics, auditing defaults, timing warning messages, auth DI, and resilience semantics. Accepted owner evidence includes the canonical legacy-authorization adapter and real DI enforcement tests.
- [x] Reconcile duplicate or stale interceptor types. The excluded Proxies archive and published compatibility classes are explicitly retained/documented; no blanket public API deletion is required by the accepted 1.x scope.
- [x] Add full-module interceptor/pipeline/transport/options/cache/resilience/correlation/audit/security/authentication/logging tests. Accepted strict owner run 9dd7e51162384aa586c68073ef9dd05d: 463 tests, 2294/2294 lines, 692/692 branches; final global gates separate.

### vc.Ifx.Proxy.Http

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 130/130 lines and 110/110 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: HTTP transport worker; Updated: 2026-09-09; Notes: IMPLEMENTATION READY; final verification explicitly handed off to Orchestrator. Stable core signatures unchanged. HttpProxyTransport is now public, preserves HttpClient constructor and adds validated HttpProxyTransportOptions; Body is HTTP payload (Request remains metadata), bounded JSON/raw/byte/stream/HttpContent mapping, request/content headers, detached response headers at HttpProxy.ResponseHeaders, real status codes, empty/HEAD/204/205 results, linked caller/context tokens and whole-attempt deadline, deterministic owned-message disposal without owning caller client/body. RetryableTransportException only for bodyless GET/HEAD with explicitly transient statuses/network/response-ended failures/timeouts; no HTTP retries and opt-out classification prevents stacking with host HTTP policy. README documents compatibility changes, buffering, charset/JSON behavior, error-body privacy, Retry-After limitation and trust boundaries. Strict command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope ProxyHttp -TestPackage vc.Ifx.Proxy.Http -CoveragePackage vc.Ifx.Proxy.Http -Filter FullyQualifiedName~ProxyHttp. Final result: 24/24 passed, no skips; 153/153 lines, 110/110 branches, 100% methods; test-results/coverage/vc.Ifx.Proxy.Http/53757d0fa3a545cca8f711f021111d96/summary.json. Real HttpClient with fake handlers; no live network. Earlier header test checkpoint failure reported in broad artifact 20ea01f040fc4d14bbc7cb8ea33403ff is resolved: .NET accepts Age as a custom request header and invalid no-body header names yield ArgumentException; final scoped test passes. Final build emitted unrelated core CS8601 at src/vc.Ifx.Proxy/Interceptors/Correlation/CorrelationInterceptor.cs:74,39; Orchestrator owns correction. git diff --check passed (CRLF notices only). No core/aggregator/shared/csproj edits by this worker; infrastructure metadata preserved. In-flight for core/global integration, zero-warning solution/Release/full suite/combined coverage/repack gates. Returning before sequential Proxy.AspNetCore assignment; not claimed.

- [x] Keep HTTP transport behavior separate from proxy core.
- [x] Use `HttpMessageHandler` fakes for all tests.
- [x] Define serialization, headers, timeout, cancellation, and error classification behavior.
- [x] Add 100% tests for HTTP methods, headers, content, success, non-success, timeout, cancellation, and disposal.

### vc.Ifx.Proxy.AspNetCore

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 446/446 lines and 190/190 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent J (Proxy.AspNetCore worker); Updated: 2026-09-09; Notes: Implementation/public contracts stable; existing constructors, protected hooks and aggregator registration methods preserved. Direct Proxy/Secrets.Abstractions contracts, System.IdentityModel.Tokens.Jwt/Microsoft.AspNetCore.App dependencies and shared metadata unchanged. README written before implementation: authenticated single-identity snapshots, conflicting-claim rejection, inactive anonymous/default tenants, claim-authorized header/path/subdomain hints, no arbitrary tenant switching or raw forwarded-header trust, request-abort/explicit cancellation propagation, fail-closed validated outbound bearer credentials. Explicit logging/HTTP context/HTTP client hosting dependencies; scoped secret-backed factories; distinct ordered interceptors forwarded to both public interfaces so DefaultProxyPipeline executes them; aggregate selects one resilience/retry owner. Canonical policy deny and Kuhn's legacy bridge deny proven through real scoped DI pipeline, no duplicate wrapping. ASP.NET model binding remains host-owned; no speculative binder contracts introduced. Dedicated IdentityTests.cs, BearerTests.cs, RegistrationTests.cs and HostingTests.cs include signed-token TestServer concurrent-request, invalid-signature and expired-token regressions. Strict `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Proxy.AspNetCore -TestSourceScope ProxyAspNetCore -TestPackage vc.Ifx.Proxy.AspNetCore -Filter FullyQualifiedName~Tests.ProxyAspNetCore -WarningsAsErrors` passed 25/25, measured 561/561 lines and 190/190 branches (100% each), 100% methods; evidence test-results/coverage/vc.Ifx.Proxy.AspNetCore/2ac7ef6f49a64ba7b413a49fb68c5739/summary.json. Package Release build with -BuildOnly -Project src/vc.Ifx.Proxy.AspNetCore/vc.Ifx.Proxy.AspNetCore.csproj -Configuration Release -NoRestore -WarningsAsErrors passed 0 warnings/errors. Wrapper serialized all checks. Explicitly authorized doc-only Observability README published Observibility namespace compatibility note added. No Proxy core/Proxy.Http/legacy Authentication tests or shared project metadata edits; existing csproj changes belong to infrastructure and are preserved. In-flight only for orchestrator-owned final global Release build/full-suite and package integration gates; targeted results do not claim full-suite coverage. No commits/push.

- [x] Isolate ASP.NET Core user, tenant, JWT, and model-binding integrations.
- [x] Register required hosting dependencies explicitly.
- [x] Define claims/header/path/subdomain tenant extraction semantics.
- [x] Add 100% tests for DI registration, user extraction, tenant extraction, token validation, enrichers, invalid contexts, and anonymous/default contexts.

### vc.Ifx.WebApi

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 280/280 lines and 116/116 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Agent C/Kuhn; Updated: 2026-09-10; Notes: F2/F3 IMPLEMENTATION READY; final global verification/review acceptance explicitly handed to Orchestrator, status remains In-flight. Corrected catalog/README/XML direct-handler versus built-in hosting semantics: aborted OCE/IOException short-circuit499 before mapping, unstarted response headers cleared before mapper, missing post-reset401/405/407/426 headers fall back500. Document normal challenge/routing/protocol responses as preferred and trusted configured mapper headers after reset; no arbitrary restoration or invented schemes. Added11 real Production WebApplication plus ApplicationBuilder Build/invoke hosting cases, including uncanceled OCE identity propagation and valid trusted header/problem-details responses. No executable package/API/dependency/shared metadata changes. Strict command `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.WebApi -TestSourceScope WebApi -TestPackage vc.Ifx.WebApi -Filter FullyQualifiedName~Tests.WebApi. -Configuration Release -WarningsAsErrors` passed109/109 zero skips/warnings,280/280 Release-optimized lines116/116branches100; artifact test-results/coverage/vc.Ifx.WebApi/aa310c6abd184df4b7fed25be48871a1/summary.json. No exclusions added. Full-source compilation/targeted Release verification `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Filter FullyQualifiedName~HostingPipelineContractTests -Configuration Release -WarningsAsErrors` passed11/11 zero skips/warnings, test-results/tests/vc.Ifx.UnitTests/723f918ac5ba4b0bb68da8600e2da0b7/tests.trx; Options.Create is fully qualified for legacy namespace compatibility. No listener/live disconnect or full-suite rerun claimed. Prior accepted evidence retained: Implementation and public contracts stable. Existing Microsoft.AspNetCore.App and Polly.Core dependencies unchanged; no project dependencies; net10.0/C# 14.0 inherited from infrastructure. Catalog artifact written first; 63 immutable statuses, safe mapping/header/body/cancellation rules, replaceable opt-in replay-safe Polly policies, validation, README and exhaustive deterministic tests implemented. Verification: `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.WebApi -Filter FullyQualifiedName~WebApi` passed 98/98, measured 327/327 lines (100%), 116/116 branches (100%), 100% methods; evidence `test-results/coverage/vc.Ifx.WebApi/6cd18b8e77bc466983bc22bc05992885/vc.Ifx.UnitTests/coverage.opencover.xml`. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project src/vc.Ifx.WebApi/vc.Ifx.WebApi.csproj -NoRestore` passed with 0 warnings/errors. Wrapper serializes all checks with -m:1 -p:BuildInParallel=false. In-flight only for orchestrator-owned zero-warning whole-solution build, full suite/global coverage and final packaged artifact verification. Earlier shared test locks, Polly 7/8 type ambiguity (tests avoid compile-time ambiguous names), and transient Secrets test compilation failures are resolved for this targeted run; no other worker files edited, no commits/push.

- [x] Treat Web API hosting infrastructure as a separate cross-cutting package, not part of proxy core or the aggregator.
- [x] Define `docs/webapi/http-response-catalog.md` as the source-of-truth design artifact before implementation. The implementation and README must match this catalog.
- [x] Define a stable HTTP response catalog that covers every standard IANA/RFC HTTP status code exposed by ASP.NET Core: informational, success, redirection, client error, and server error responses. Non-standard vendor codes are excluded unless explicitly approved and documented.
- [x] For each response catalog entry, define the status code, reason phrase, default title, default safe detail message, RFC/problem-details type URI, retryability classification, and whether the detail is safe for clients.
- [x] Include common production failures explicitly: `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict`, `422 Unprocessable Entity`, `429 Too Many Requests`, `500 Internal Server Error`, `502 Bad Gateway`, `503 Service Unavailable`, and `504 Gateway Timeout`.
- [x] Expose the response catalog as immutable lookup APIs, not mutable public dictionaries. Add direct lookup by status code and typed helpers for common responses.
- [x] Ensure global exception handling maps known exceptions to catalog entries and never leaks exception details unless explicitly configured.
- [x] Keep resilience artifacts policy-based and replaceable: Polly retry, timeout, and transient HTTP/server-error classification belong behind small framework abstractions.
- [x] Add 100% tests for response catalog completeness, immutability, lookup behavior, exception mapping, problem-details output, retryability classification, DI registration, and resilience defaults.

### vc.Ifx.Roslyn

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 22/22 lines and 0/0 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Roslyn worker; Updated: 2026-09-09; Notes: implementation ready; awaiting global integration. Shared contracts STABLE: DiagnosticDescriptors.All and IFX1000/1001 descriptors, DiagnosticCategories.Maintainability, DiagnosticPropertyNames.DiagnosticId, additive DiagnosticIdPattern.ReferenceMatcher; existing IDs/matcher unchanged. netstandard2.0/C# 14. Implemented catalog, README, release tracking, and 42 passing SharedContracts tests. Build/test: `dotnet test tests/unit/Ifx.UnitTests/Ifx.UnitTests.csproj --no-restore --filter FullyQualifiedName~Roslyn.SharedContracts -m:1 -p:BuildInParallel=false -p:GeneratePackageOnBuild=false` (42 pass; initial collector invocation unavailable during infrastructure migration). Measured coverage: `dotnet test tests/unit/Ifx.UnitTests/Ifx.UnitTests.csproj --no-build --no-restore --filter FullyQualifiedName~Roslyn.SharedContracts -m:1 -p:BuildInParallel=false -p:GeneratePackageOnBuild=false -p:CollectCoverage=true -p:IfxCoveragePackage=vc.Ifx.Roslyn -p:CoverletOutput=<repo>/artifacts/coverage/roslyn-shared/` passed 42/42, 100% lines (22/22 sequence points), 100% branches reported (0 branch points), 100% methods (3/3). `dotnet build src/vc.Ifx.Roslyn/vc.Ifx.Roslyn.csproj --no-restore -m:1 -p:BuildInParallel=false -v:minimal` passes with one NU5104 from centrally pinned prerelease Microsoft.CodeAnalysis.Analyzers leaking into package dependencies; infrastructure should privatize build-analyzer assets. Final verification explicitly handed to Orchestrator: resolve packaging warning, recheck packaged host dependencies, zero-warning solution build, full suite and global coverage gates. Initial test attempt also hit unrelated Storage.Abstractions missing README during pack; tests succeeded with package generation disabled. Analyzer/code-fix adoption and legacy CA2207 provider mismatch documented in catalog for later owners; no consumer files edited.

- [x] Keep `netstandard2.0` for Roslyn compatibility.
- [x] Define shared diagnostic IDs, categories, descriptors, and helper APIs for vc.Ifx-owned diagnostics.
- [x] Define shared source-metric models and helpers only when they are needed by both analyzers and reporting. Keep saved-report generation out of this package unless the package is explicitly renamed or split for reporting. No shared metric consumer need found; no models added.
- [x] Define `docs/roslyn/diagnostic-catalog.md` as the source of truth for `IFX####`, selected `CA####`, and selected `CS####` remediation support. Catalog entries must record owner, category, severity, title, help link, fix availability, and whether the diagnostic is emitted by vc.Ifx, the C# compiler, or Microsoft.CodeAnalysis.NetAnalyzers.
- [x] Do not re-emit `CS####` compiler diagnostics or `CA####` Microsoft analyzer diagnostics just to own the ID. Add vc.Ifx analyzers only when no upstream diagnostic exists or when framework-specific policy cannot be expressed by an upstream rule.
- [x] Avoid runtime-framework dependencies.
- [x] Add 100% tests for descriptors, catalog integrity, syntax helpers, semantic helpers, and diagnostic metadata. No syntax/semantic helpers exported; matcher scope and consumer compatibility covered.

### vc.Ifx.Analyzers

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 1590/1590 lines and 1083/1083 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Analyzer worker (previous Roslyn worker); Updated: 2026-09-09; Notes: implementation ready; awaiting global integration. Full assigned Analyzers scope implemented and tested, including legacy VBD/SEC/CQ/framework helpers and Ifx001Signature; Roslyn final verification handoff DONE to Orchestrator. Shared IFX1000/1001 contracts unchanged; IFX1100 retains ifx-control-nesting-v1; IFX2000-2007 remain generator-owned. Retained all legacy rule APIs without broad activation or new coverage exclusions; exact export set tested. Fixed generic usage identity, compilation-reference dependencies, source-order dependency traversal, nested namespace class counting, nesting depth, SQL concatenation/interpolation and inaccurate security guidance; added cancellation checks, malformed-source, generated, suppression and concurrent-reuse tests. Strict verification: `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Analyzers -Filter 'FullyQualifiedName~Roslyn.Analyzers|FullyQualifiedName~Roslyn.DiagnosticDebtAnalyzerTests|FullyQualifiedName~Roslyn.SharedContracts'` passed 506/506 (460 analyzer cases plus 46 original debt/shared regressions), whole module 100% lines (2024/2024), branches (1090/1090), methods. Evidence: test-results/coverage/vc.Ifx.Analyzers/4803bd0e0a104e059b89cc2595043c1c/vc.Ifx.UnitTests/coverage.opencover.xml. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project src/vc.Ifx.Analyzers/vc.Ifx.Analyzers.csproj -WarningsAsErrors` passed with 0 warnings/0 errors. netstandard2.0/C#14 retained. README, release metadata and narrowly patched analyzer catalog entries updated. Final verification explicitly handed to Orchestrator: whole-solution zero-warning build, full suite, global coverage and package/host integration (wrapper disables packaging; historical shared NU5104 was already routed to packaging owner). Latest broader test build still reported CodeFixes CS1574/IDE0161 warnings; no analyzer warnings. No CodeFixes/shared build files edited; CodeFixes now assigned to generator worker Schrodinger. Return rather than wait for unrelated global gates.

Continuation closed locally (2026-09-09): Full legacy review and whole-module test/warning gates passed; the earlier bounded debt/nesting result is superseded by the strict evidence above. Documented compatibility limitations remain explicit policy, not hidden exclusions. Global acceptance stays with Orchestrator.

- [x] Define analyzer scope and diagnostic catalog, including the existing diagnostic-debt analyzer behavior for `CS####`, `CA####`, and `IFX####` references in comments, suppressions, and pragmas.
- [x] Inventory common `CA####` and `CS####` issues found in the repository. For each issue, classify it as upstream-owned, vc.Ifx-policy-owned, code-fix-only, ignored with rationale, or obsolete.
- [x] Add analyzers for missing framework-level rules only when an equivalent `CA####` or `CS####` does not exist. New rules use `IFX####` IDs, not borrowed `CA####` or `CS####` IDs.
- [x] Add complexity analyzers only for source-level policy diagnostics. Persist complexity measurements through the reporting workstream, not by writing files from analyzer execution.
- [x] Add analyzer options for project-specific policy only where configuration is necessary for repeatable builds; avoid rules that depend on local machine state or live network calls.
- [x] Ensure analyzers are deterministic and cancellation-aware. All retained rules tested for concurrent reuse, cancellation/reuse, generated exclusion and malformed source; dependency enumeration also tested for mid-traversal cancellation.
- [x] Add analyzer test harness.
- [x] Add 100% tests for every diagnostic: no diagnostic, diagnostic, severity, location, message, config, generated-code exclusion, concurrent execution, and cancellation where practical. Whole analyzer module: 2024/2024 lines, 1090/1090 branches; legacy policies and export boundaries documented.

### vc.Ifx.CodeFixes

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 162/162 lines and 176/176 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (CodeFixes global verification handoff); Updated: 2026-09-09; Notes: LOCAL IMPLEMENTATION READY; shared IFX1000/1001 contracts unchanged. Matrix created before implementation; bounded debt scaffolds/Fix All, reviewed IFX005 metadata reorder and CA1062 null guard; all 15 unsafe/duplicate legacy providers retired but constructible (CA2207 mismatch explicitly withdrawn). `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.CodeFixes -TestSourceScope Roslyn/CodeFixes -TestPackage vc.Ifx.CodeFixes -WarningsAsErrors` passed 96/96 tests, 194/194 lines, 176/176 branches, strict full-module 100%, artifact 519d738e3ea74577b777bfa81c31bf07. Actual SDK CA1062 diagnostic removed by compiled action; compile/no-fix/trivia/multi-project Fix All/cancellation and legacy regression tests pass. Release package project mutex build with -WarningsAsErrors passed 0 warnings/errors, including corrected CS8602 flow; -m:1 -p:BuildInParallel=false throughout. Source/test edits frozen for final full rerun. In-flight: Nash catalog row handoff recorded in docs/roslyn/code-fix-support-matrix.md; infrastructure final pack and orchestrator global solution/full-suite/combined coverage. No shared/Gate 2 edits in this stage; remaining CA/CS areas deferred unless safe upstream gap proven.

- [x] Pair each exported code fix with its cataloged source. Gate 3 reconciled catalog/matrix: IFX1000/1001 debt Fix All, bounded IFX005 and CA1062 reviewed single fixes; 15 compatibility providers retired/unexported.
- [x] Select verified upstream remediation gaps without duplicate emitters/fixes. Orchestrator accepts bounded CA1062 null guards tested against the actual SDK analyzer; no CS action is promised without a verified safe gap.
- [x] Evaluate the high-value starter list. Explicit 2026-09-10 selection acceptance covers debt/justification scaffolds and reviewed guards; using/style/disposal/cancellation/XML/release-tracking areas remain upstream-owned or consumer-reviewed per support matrix. Do not restore unsafe fixes to fill this list. Recorded strict coverage: 96 tests, 194/194 lines, 176/176 branches.
- [x] Maintain `docs/roslyn/code-fix-support-matrix.md` listing diagnostic ID, source diagnostic package, fix provider type, Fix All support, limitations, behavior-risk level, and target test file.
- [x] Preserve formatting and trivia.
- [x] Preserve semantics. Any fix that may change behavior must be opt-in, single-diagnostic, and documented in the support matrix.
- [x] Add code fix test harness.
- [x] Add 100% tests for every fix, no-op cases, multi-location fixes, formatting, and Fix All behavior.

### vc.Ifx.Generators.Abstractions

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 39/39 lines and 0/0 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Generator abstractions worker; Updated: 2026-09-09; Notes: IMPLEMENTATION READY; attribute contract STABLE. Added passive GenerateEndpointAttribute(route, httpMethod), retained all GenerateEnumeration/GenerateInterceptors constructor names, aliases, defaults and null/array behavior; no package dependencies or generator implementation. Complete v1 design: docs/roslyn/minimal-api-generator-contract.md. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage vc.Ifx.Generators.Abstractions -TestSourceScope Generators/Abstractions -TestPackage vc.Ifx.Generators.Abstractions -Filter FullyQualifiedName~Generators.Abstractions` passed 31/31 tests, 43/43 lines (100%), 0/0 branch points, strict gate passed; report test-results/coverage/vc.Ifx.Generators.Abstractions/10971deb59764e1bb0c3b3cf0efa21a4/summary.json. Mutex build with -BuildOnly -Project src/vc.Ifx.Generators.Abstractions/vc.Ifx.Generators.Abstractions.csproj -NoRestore passed 0 warnings/errors. All dotnet runs serialized with -m:1 -p:BuildInParallel=false. Remains In-flight: Orchestrator owns final package refresh, zero-warning solution build, full suite and combined coverage; future generator owner must implement reserved IFX2000-2007 diagnostics/catalog and compile/runtime/host tests. Return for sequential assignment.

- [x] Define public marker attributes for source generators, including the minimal API endpoint attribute.
- [x] Keep attributes passive: no runtime behavior, no ASP.NET Core dependency unless the public contract explicitly requires it and the dependency is documented.
- [x] Version attribute constructor parameters and settable properties conservatively so generated-code contracts remain source-compatible.
- [x] Add 100% tests for attribute construction, defaults, property assignment, null handling, equality expectations where applicable, and XML documentation examples.

### vc.Ifx.Generators

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 1125/1125 lines and 514/514 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Prior owner record: Owner: Orchestrator (global verification handoff); Updated: 2026-09-09; Notes: Local generator plus WebApi integration complete. Frozen attributes unchanged; no netstandard-to-net10 runtime reference. `pwsh -NoProfile -File src/vc.Ifx.Generators/verification/Test-WebApiIntegration.ps1` uses the mutex runner and a local scoped reference wrapper, no shared-file edits: 134 passed, 1437/1437 lines and 516/516 branches (100%), artifacts 8c69b8bfb566437b8adb8a449ea31009. Actual generated handlers use AddIfxWebApi/middleware/catalog; safe default/custom ProblemDetails mappings, HEAD, direct catalog results and cancellation verified. Earlier extracted NuGet consumer compiled with zero warnings/errors, artifacts 7307d7d14af848a6bb93da33263037b5. In-flight only for infrastructure Routing 2.3.12 centralization/final package refresh and global gates. Worker proceeding sequentially to CodeFixes; exact evidence/limitations in contract.

- [x] Define generator inputs, generated API, diagnostics, and incremental behavior.
- [x] Add a minimal API endpoint generator driven by an attribute in `vc.Ifx.Generators.Abstractions`. The attribute must be usable without referencing the generator implementation package.
- [x] Define `docs/roslyn/minimal-api-generator-contract.md` before implementation: accepted target shapes, route template source, HTTP method source, request/response mapping, DI dependency access, authorization metadata, OpenAPI metadata, cancellation-token handling, problem-details behavior, generated extension method naming, and binary compatibility expectations.
- [x] Prefer explicit attributes over naming conventions. Avoid runtime reflection and avoid scanning assemblies at startup.
- [x] Generate deterministic endpoint registration code that can be called from application startup, for example `app.MapGeneratedIfxEndpoints()` or a similarly stable extension method.
- [x] Emit bounded v1 diagnostics for invalid endpoint attributes, unsupported method signatures, duplicate routes, ambiguous HTTP methods, inaccessible target types, unsupported payloads and missing route metadata. Explicit 2026-09-10 acceptance: IFX2001 rejects declared unsupported signature shapes, IFX2006 rejects direct/delegate-array payloads except service parameters; arbitrary DTO/generic collection/custom-converter serialization correctness remains consumer-tested, not universal static proof. Ordinary supported arrays remain valid. IDs and frozen attributes unchanged; contract/catalog location and legacy GEN002 notes reconciled.
- [x] Ensure generated minimal API endpoints integrate with `vc.Ifx.WebApi` problem-details and response catalog behavior without introducing a hard runtime dependency cycle.
- [x] Keep the generator independent from ASP.NET Core runtime execution. Generated source may reference ASP.NET Core abstractions in the consumer project, but the generator itself must stay Roslyn-compatible and `netstandard2.0`.
- [x] Ensure generated output is deterministic.
- [x] Add snapshot or golden-file tests for generated code.
- [x] Add 100% tests for valid inputs, invalid inputs, incremental caching, diagnostics, cancellation, generated source compile verification, and runtime smoke tests using ASP.NET Core in-memory hosting.

### vc.Ifx

Status: [ ] Ready [ ] In-flight [ ] Blocked [x] Complete
Owner: Orchestrator (accepted worker handoff); Updated: 2026-09-10; Notes: API, boundary, README and metadata reviews accepted; exact Release coverage 1137/1137 lines and 803/803 branches. Command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage -Configuration Release -NoBuild -WarningsAsErrors, with IFX_REPORT_BUILD pointing to global-20260910-03. Build global-20260910-03 passed zero warnings/errors; full coverage d27e86fffbba406da1c533510c9948fb passed 3617 unit + 15 integration tests, zero skips; paired report passed/issues0; archive run 59468a485ff34d26884375e111912ac6 validated all 28 pairs against tested payloads, 19 validator checks and final staged hashes passed. Exact commands/results: docs/planning/local-verification-20260910.md. Prior handoffs below are historical and superseded for global acceptance.
Verification refresh (2026-09-10): same exact strict Release command below rerun after infrastructure multi-source readiness and Proxy handoff; 1095/1095 passed, no skips, no warning/error output under -WarningsAsErrors; entire vc.Ifx 1137/1137 lines, 803/803 branches, 100% methods. Fresh evidence: test-results/coverage/vc.Ifx/efaccb39823f41daa0d1ad94f5b7c968/summary.json and vc.Ifx.UnitTests/tests.trx. No source/test changes or exclusions in this refresh. Local 100 milestone reconfirmed; implementation ready; awaiting global integration, final verification remains Orchestrator.
Prior owner record: Owner: Aggregator worker (Nash, explicit Orchestrator handoff); Updated: 2026-09-09; Notes: implementation ready; awaiting global integration. FINAL VERIFICATION explicitly handed off to Orchestrator; retain In-flight for unfiltered full suite, combined coverage, solution/pack acceptance. Final local verification completed 2026-09-10: 1095/1095 selected tests passed, no skips, in BOTH Release and Debug with -WarningsAsErrors. Entire vc.Ifx module, no source exclusions: Release 1137/1137 lines, 803/803 branches and 100% methods (test-results/coverage/vc.Ifx/68d0069ce1df4c438fd3c10454642b48); Debug 1556/1556 lines, 813/813 branches and 100% methods (test-results/coverage/vc.Ifx/c4b337fa6436451c991bfde30870efac). Exact strict command: pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -TestSourceScope 'Aggregator;Extensions;Logging;Pagination;Providers;Storage;ConstantsTests.cs;FrameworkConstantsTests.cs;CorrelationIdProviderTests.cs;FrameworkInfoProviderTests.cs;IFrameworkInfoProviderTests.cs;IRequestIdProviderTests.cs;OptionsTests.cs;RequestIdProviderTests.cs' -TestPackage vc.Ifx -CoveragePackage vc.Ifx -Configuration Release -WarningsAsErrors; repeat with -Configuration Debug. Storage scope includes provider compatibility tests; not a full-suite claim. Preserved all public signatures and prior Orchestrator fixes. Fixed numeric/enum/date/duration overflow fallback and rounded floating integer boundaries; removed only proven unreachable class-constrained/redundant conversion paths. StorageRegistrationBuilder now activates captured options and named concrete providers; legacy extension registration remains IStorageProvider-only, with tested resolve-once portable cast composition documented. Logging registration now keeps both configured interceptors, snapshots thresholds, and deduplicates Add methods per implementation while Use methods retain append behavior. Missing/single-file compilation timestamps return MinValue while retaining normal local-offset behavior. Empty-result file enumeration honors prior cancellation. Reflection stack lookup is explicitly best-effort with NoInlining inspection/wrapper boundaries and genuine Release caller tests plus missing/legacy metadata tests. Aggregator README documents quirks, boundaries and behavioral changes; narrowly authorized Storage.Abstractions README refresh removes stale missing-provider claims without touching frozen source. Changes confined to aggregator source/tests, two reflection fixtures, authorized READMEs and gate/plan documentation. Earlier CodeFixes warning and ProxyAspNetCore compile failure were bypassed via infrastructure source selection, not suppressed or claimed fixed. git diff --check passed. Gate 3 delegated decisions already recorded; worker returning immediately without another claim.

- [x] Decide whether this remains an aggregator package or becomes a compatibility shim.
- [x] Keep direct dependencies intentional and documented.
- [x] Avoid reintroducing implementation dependencies into abstraction-only consumers.
- [x] Add integration-style unit tests for package-level extension methods and aggregate DI registration.

### Utility project regrouping

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Copilot CLI; Updated: 2026-10-14; Notes: Consolidated archive contracts and BCL GZip/TAR/ZIP providers into Ifx.Archiving; SharpCompress remains in optional Ifx.Archiving.SevenZip. Removed the empty Web.AspNetCore placeholder and the unnecessary Ifx aggregator reference from Ifx.Storage. Serialized Release builds passed with zero warnings/errors: `pwsh -NoProfile -File scripts\Invoke-FrameworkTests.ps1 -Project src\Ifx\Ifx.Archiving\Ifx.Archiving.csproj -BuildOnly -Configuration Release -WarningsAsErrors`; same command with `Ifx.Proxy.Interceptor\Ifx.Proxy.Interceptor.csproj` and `Ifx.Storage\Ifx.Storage.csproj`. Archive tests passed 33/33 and SevenZip tests 19/19 using the wrapper with `tests\unit\Ifx.Archiving.GZip.UnitTests\Ifx.Archiving.GZip.UnitTests.csproj` and `tests\unit\Ifx.Archiving.SevenZip.UnitTests\Ifx.Archiving.SevenZip.UnitTests.csproj`, respectively, plus `-Configuration Release -WarningsAsErrors`. Storage tests and coverage remain unmeasured. `dotnet sln vc.Ifx.slnx list` and exact inventory comparison passed: 53/53 scoped projects listed, zero missing paths, zero unlisted projects. Dependency validator remains blocked by absent docs\docs.csproj.

### Solution project inclusion

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Copilot CLI; Updated: 2026-10-14; Notes: Removed solution entries and project references for merged Filtering, Proxy interceptor, and archive projects plus the empty Web.AspNetCore project; preserved current solution edits. `dotnet sln vc.Ifx.slnx list` passed; XML inventory comparison found 53/53 projects under src, tests, performance, and scripts listed exactly once with all paths present. `scripts\Test-FrameworkDependencies.ps1` remains blocked because docs\docs.csproj is absent. Full-suite coverage and dependency validation remain open; status stays In-flight.

## Parallel Assignment Map

- Agent A: abstraction packages and primitive contracts.
- Agent B: storage packages.
- Agent C: secrets packages.
- Agent D: filtering and querying packages.
- Agent E: pipeline, gRPC, and observability.
- Agent F: proxy core, HTTP, ASP.NET Core proxy integration.
- Agent G: Roslyn shared contracts, analyzers, code fixes, and diagnostic catalog.
- Agent H: package metadata, coverage infrastructure, CI gates, and durable analyzer/coverage reporting.
- Agent I: aggregator package and cross-package verification.
- Agent J: WebApi response catalog, global exception handling, problem-details integration, and Polly resilience policies.
- Agent K: generator abstractions, generators, minimal API endpoint attributes, generated endpoint registration, and generator integration tests.

Agents may work in parallel under the dispatch readiness rules above. If a project requires a contract change in another package, the agent must mark the dependent project `Blocked`, document the needed contract, and stop before making cross-boundary edits.

## Agentic Implementation Rules

- [ ] Each agent claims exactly one project section or gate by setting `In-flight`, owner, date, and a one-line scope before editing.
- [ ] Each agent checks the dependency order and dispatch readiness rules before claiming project implementation work.
- [ ] Each agent writes or updates the package README as part of the same workstream as code changes.
- [ ] Shared contracts are changed only by the owning package agent. Dependent agents document requested changes in the blocked project's Notes line.
- [ ] An agent adding a diagnostic, code fix, generator attribute, or response catalog entry also adds the matching tests and package documentation in the same change.
- [ ] Agents use the support matrix or response catalog as the source of truth before adding new public API. Duplicate concepts are consolidated before implementation begins.
- [ ] Agents create or update the named design artifact first, then implement code and tests against that artifact. If the artifact and implementation disagree, the project stays `In-flight`.
- [ ] Agents record the exact verification command and result in the project Notes line before moving from `In-flight` to `Complete`.
- [ ] A project cannot be marked `Complete` when it depends on a `Blocked` project unless the dependency is optional and explicitly documented.
- [ ] Agents do not edit another agent's `In-flight` section unless the owner explicitly hands it off in the Notes line.

## Plan Review Loop

### Review Pass 1: Boundary Check

- [x] Confirmed the added work keeps WebApi, proxy, Roslyn, analyzers, code fixes, generators, and aggregator responsibilities separate.
- [x] Clarified that `CS####` and `CA####` diagnostics remain compiler/Microsoft-owned unless vc.Ifx adds a truly missing framework policy.
- [x] Added WebApi as a first-class cross-cutting package instead of hiding HTTP response behavior in proxy or aggregator work.

### Review Pass 2: Parallelism Check

- [x] Split Roslyn diagnostic catalog, WebApi response catalog, and minimal API generator work into separate agent lanes.
- [x] Added source-of-truth artifacts so agents can work independently without inventing duplicate APIs.
- [x] Added blocking rules for cross-package contract changes.

### Review Pass 3: Verification Check

- [x] Added explicit 100% test expectations for catalog completeness, code-fix behavior, generator diagnostics, and runtime smoke tests.
- [x] Required every diagnostic, code fix, generator attribute, and response catalog entry to ship with tests and README updates.
- [x] Required agents to record exact verification commands before marking work complete.

## Regression Re-Verification

When a `Complete` project's dependency changes contract (a project it consumes, or a project it is consumed by), the owning agent re-runs that project's targeted test command and re-confirms its coverage threshold before any other status change is accepted. Agents record the re-verification date and result in the project's Notes line. A `Complete` project that fails re-verification reverts to `In-flight` until fixed.

## Escalation

Agents do not auto-resolve `Blocked` status. When a project is `Blocked`, the agent documents the blocking contract question in that project's Notes line and stops. The plan owner decides how to proceed and updates the status.

## Verification Commands

Use the serialized runner and a fresh build capture. Preserve the printed coverage
directory for the subsequent report and package commands. See
[final local verification](local-verification-20260910.md) for the complete exact
build/coverage/report/archive sequence and [build identity](../testing/build-provenance.md)
for scoped selection and no-build rules. Do not run independent raw builds/tests
against shared outputs while another agent holds the repository build/test mutex.

```powershell
$build = Join-Path $PWD ('test-results/reporting/' + [Guid]::NewGuid().ToString('N'))
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly `
  -Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors -ReportBuildDirectory $build
$env:IFX_REPORT_BUILD = $build
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -FullCoverage `
  -Configuration Release -NoBuild -WarningsAsErrors
```

Gate 1 is complete. Agents document the exact targeted command, selection,
configuration, result and fresh coverage path when re-verifying a changed package.

## Root library consolidation

### Runtime and compiler compression

Namespace follow-up assigned to Codex, 2026-11-08: remove Abstractions folder and
namespace segments, move shared types into their immediate owning parent, update
all consumers and compiler metadata-name strings, and verify solution and packages.
This owner instruction supersedes the earlier public-namespace preservation claim
for the affected contracts. Preserve unrelated concurrent source changes.

Reporting location follow-up, 2026-11-08: the owner requested the Reporting
executable back under src/Ifx/Ifx.Roslyn.Reporting. Move its project and sources,
retain IsPackable=false and IsReportingHost=true, reference the shared Roslyn
parent, and update solution, tests, package inventories, and script entrypoints.

Source and benchmark follow-up assigned to Codex, 2026-11-08: remove the extra
src/Ifx path level, move all nine source projects directly under src, and align
benchmark projects with Ifx and Ifx.Integrations. Keep local storage and pipeline
benchmarks with core behavior; caching-interceptor benchmarks follow Integrations.
Preserve every existing benchmark and verify discovery plus bounded Dry execution.

Verified final follow-ups, 2026-11-08: all Abstractions source folders and namespace
segments removed; shared artifacts now reside in their owning parents. Reporting
is a non-packable executable at src/Ifx.Roslyn.Reporting and references its shared
Roslyn parent. All nine source projects are direct children of src. On Windows the
locked original src/Ifx directory was reused as the core project folder, removing
the nested src/Ifx/Ifx level. The two benchmark projects are Ifx.Benchmarks and
Ifx.Integrations.Benchmarks; all 31 discovered benchmark methods were retained.

Final serialized Release build passed with zero warnings/errors
(test-results/flattened-src-build.log); all 4,037 tests passed, zero failures/skips
(test-results/flattened-src-tests.log). Eight package/symbol pairs, 22 validator
checks, and isolated compiler/code-fix execution passed
(test-results/flattened-src-packages.log). Benchmark ListOnly passed with 27 core
and four integration methods (test-results/aligned-benchmarks-list.log). Dry smoke
checks passed one core case and two parameterized integration cases
(test-results/aligned-benchmarks-core-dry.log and aligned-benchmarks-integrations-dry.log).
These are execution checks, not steady-state performance baselines. The relocated
Reporting executable passed request-file input and JSON/Markdown output at
test-results/reporting-flat-src-090db5309aef4b0cba569c9df52e1c0a. Current hierarchy
checks and frontmatter validation passed, the latter with zero violations across
680 documents. Existing coverage/release acceptance limitations remain unchanged.

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex; Updated: 2026-11-08; Notes: Current owner instructions select eight
production libraries: Ifx; Ifx.Integrations, .Azure, .Windows; Ifx.Roslyn,
.Analyzers, .Generators, .CodeFixes. Reporting is a separate executable named
Ifx.Roslyn.Reporting. Public namespaces retained. Empty retired project directories
were removed from the checkout through a reversible archive after verifying source
migration. The proposed single compiler assembly was rejected by RS1038; the owner
explicitly selected a separate CodeFixes project. No analyzer suppression added.
Verification results are recorded below when complete; coverage acceptance remains
open under the existing plan standard. Earlier project counts are historical.

Verified 2026-11-08: eight source libraries and 21 solution projects pass
`python scripts/Test-ProjectHierarchy.py`. Serialized Release solution BuildOnly
passed with zero warnings/errors (test-results/compressed-build.log). Serialized
Release solution tests with WarningsAsErrors passed 4,037 tests across all eight
test projects, zero failures/skips (test-results/compressed-tests.log). The wrapper
with `-BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj -Configuration
Release -WarningsAsErrors` passed eight package/symbol pairs, 22 package-validator
checks including 14 rejected mutations, isolated analyzer/generator loading and
execution, and discovery/application of a packaged code-fix action. Evidence:
test-results/compressed-packages.log and compressed-packages/d93960a4b42545ea8282c7ca6773ea3d.
The renamed Reporting executable passed request-file read and JSON/Markdown output
checks at test-results/reporting-compressed-io. No coverage percentage, publishing,
or Visual Studio UI acceptance is claimed. Existing legacy coverage/docs-project
gate assumptions remain unresolved; this plan status therefore stays In-flight.

Abstractions follow-up, Codex, 2026-11-08: restored the separate Ifx.Abstractions
library from Ifx/Abstractions, preserved public namespaces, and referenced it from
Ifx under the child-Abstractions exception. The solution has 26 source libraries
and 39 projects. `python scripts/Test-ProjectHierarchy.py` passed.
`pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx
-Configuration Release -WarningsAsErrors` passed all 4,036 tests with no failures
or skips; log: test-results/restore-abstractions-tests.log. Coverage limitations
below remain. Earlier consolidation counts are historical.

Folder follow-up, 2026-11-08 (Codex): removed the unnecessary Modules directory
and moved its contents directly under Ifx. Kept general and Workday-specific
primitives distinct. Updated source exclusions, generator fixture discovery, and
the ownership documentation. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1
-Project vc.Ifx.slnx -Configuration Release -WarningsAsErrors` passed all 4,036
tests with zero failures/skips; log: test-results/flatten-ifx-tests.log.
`python scripts/Test-ProjectHierarchy.py` passed. Coverage limitations below remain.

Status: [ ] Ready [x] In-flight [ ] Blocked [ ] Complete
Owner: Codex; Updated: 2026-11-08; Notes: User-assigned consolidation implemented: 17 libraries merged into Ifx; 25 source libraries and 38 solution projects remain. Parent-to-child references removed; nested projects reference compatible retained parents, with Abstractions exempt. `python scripts/Test-ProjectHierarchy.py` passed. `pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -Project vc.Ifx.slnx -BuildOnly -Configuration Release -WarningsAsErrors` passed with zero warnings/errors. Same wrapper without BuildOnly passed 4,036 tests across eight test projects, zero failures/skips. Exact logs: test-results/consolidation-build.log and test-results/consolidation-all-tests.log. No coverage measurement or package publication claimed; legacy coverage/release infrastructure still assumes two test projects and an absent docs project. Status stays In-flight under the plan's coverage completion standard. See docs/architecture/root-library-consolidation.md for migration and current ownership.

## Optional archive packages, 2026-12-16

ADR-0008 owns the extraction boundaries and compatibility requirements. The archive
projects own the provider source files and retain their original namespaces.
The full package forwards the moved public types. Package validation covers both
optional consumer dependency graphs, full package registration, and unchanged
caller bytes compiled against the pre-split Ifx assembly.
