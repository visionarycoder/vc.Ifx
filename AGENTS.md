---
title: Repository Instructions
doc_type: instruction
status: active
last_updated: 2026-12-15
---
# Repository Instructions

## Agent harness entry points

Codex, Claude Code, and Gemini CLI startup hooks direct agents to this file and [.agents/README.md](.agents/README.md). OpenCode loads this root `AGENTS.md` natively. The hook definitions are in `.codex/hooks.json`, `.claude/settings.json`, and `.gemini/settings.json`.


## Scope and precedence

These are the maintenance instructions for vc.Ifx. Apply the current assignment and owner decisions first. Use the active plan for claims and evidence, the solution and project files for membership and target frameworks, global.json for SDK selection, Directory.Build.props and Directory.Build.targets for language and coverage, and Directory.Packages.props for dependency versions. Local construction instructions may override a repository default within their declared project or path scope. State the rule, scope, and technical reason in the nearest applicable guidance. When a check enforces the default, use its narrow configuration or source-level exception so the effective rule and the gate agree. User decisions and adopted Governance requirements retain precedence. Examples, archived project names and historical verification reports cannot override the current baseline. Stop affected work and report unresolved conflicts.

All human-readable content follows the ecosystem [Simplified Technical English writing standard](https://github.com/visionarycoder/vc.Lingua/blob/main/docs/writing-standard.md); ambiguous terms are locked in the [locked-term dictionary](https://github.com/visionarycoder/vc.Lingua/blob/main/docs/locked-terms.md).

During a governed application assignment this repository is read-only. Follow the suite’s adopted Governance revision, Scribe procedure, specialist assignments and independent testing rules. A skill or local maintenance checklist grants no suite write authority.

Keep production Ifx APIs within the [[docs/architecture/root-library-consolidation#Infrastructure scope|infrastructure scope]]. Each application component owns its business contracts and objects. Reuse alone cannot justify moving them into a shared infrastructure project.

## Coding and quality gates

Follow the [Markdown authoring guidance](.agents/instructions/documentation-governance.instructions.md) when editing repository documentation.

| Rule | Source of truth | Enforcement |
| --- | --- | --- |
| C# conventions and layout | [C# instructions](.agents/instructions/csharp.instructions.md), [.editorconfig](.editorconfig), and this file | Build diagnostics and [layout check](scripts/Test-CSharpLayout.ps1). Suggestions remain advisory. |
| Static analysis | [Build settings](Directory.Build.props) and [diagnostic severities](GlobalAnalyzerConfig.globalconfig) | Release CI treats enabled warnings as errors. Test projects retain their declared analyzer settings. |
| Tests and coverage | [Testing instructions](.agents/instructions/testing.instructions.md) | The test-writing agent strives for 100% executable line and branch coverage. PR CI blocks uncovered changed executable lines and branch points. Whole-package coverage is reported. |
| Dependency, package and evidence checks | [Framework Quality Gate](.infra/yaml/framework-quality/action.yml) | CI validates architecture, build and test provenance, package contents and isolated consumption before publication. |
| Instruction and documentation consistency | [Instruction check](scripts/tests/instructions.test.js) and [VBD workflow](.github/workflows/vbd-analysis.yml) | CI validates scoped instructions, front matter and solution inventory. |

## Maintenance baseline

Require [instruction consistency](https://github.com/visionarycoder/vc.Governance/blob/1ce2b60667f7a111ee61e7453d8c6548d0e68d2b/docs/software-delivery-governance/work/work-acceptance.md#instruction-consistency) for every candidate. Run `npm run instructions:check` locally. Use `npm run instructions:check -- <path-to-vc.Agentic>` for the coordinated check against the checkout pinned in [publish.yml](.github/workflows/publish.yml). Review affected guidance against the implementation. Record the paths or no-impact rationale, candidate commit and successful CI link before acceptance. Resolve contradictions and rerun after any change.

- Core runtime and provider code live under `src/Ifx` by capability. The `Ifx` project builds the runtime assembly and ships it as the `vc.Ifx` NuGet package. Default builds target `net10.0` and `net10.0-windows`. The publication workflow restores the Android workload and adds `net10.0-android` with `IfxBuildAndroid=true`. ASP.NET Core hosting and its runtime reference belong to the server and Windows assets. Only the Windows target includes `Messaging/Msmq` and its package dependency. Roslyn contracts, analyzers, generators, and code fixes have separate projects and `vc.Ifx.Roslyn.*` packages. Reporting owns file I/O.
- Analyzers, generators, code fixes and reporting reference the shared compiler project `Ifx.Roslyn.Core`. Verify the project inventory and references with `python scripts/Test-ProjectHierarchy.py`.
- Place shared artifacts in their immediate owning namespace and folder. Do not introduce Abstractions folders or namespace segments in production source.

- Apply Juval Lowy's Volatility-based Decomposition (VBD), modern software practices, and concise communication. Document deliberate compatibility exceptions.
- Use the stable SDK selected by `global.json` and the shared `LangVersion` in `Directory.Build.targets`. The baseline is SDK 10.0.401 / C# preview. Review language changes when updating the SDK.
- Root production namespaces at `vc.` and follow the owning project and capability. Use file-scoped namespaces and unprefixed identifiers. Do not use underscore-prefixed identifiers.
- Use the exact project RootNamespace followed by the case-sensitive directory segments below the project. When moving a file, update its namespace, imports, qualified references, generators and metadata lookups in the same change. Start owned namespaces with `vc.`. Use one file-scoped namespace and one top-level type per C# file. Nested declarations stay with their owner. Name the file after the type, ignoring generic parameters when it is the only type of that name in its namespace. If different arities coexist, keep the non-generic name and suffix each generic filename. Use `Identity.cs` and `IdentityOfT.cs` for `Identity` and `Identity<T>`. For multiple parameters use their declared names joined by `And`, as in `QuerySpecOfTAndTResult.cs`. Re-evaluate siblings on addition or removal. Only actual partial declarations may use a descriptive suffix such as `Identity.Serialization.cs`. Keep a primary file for the type. Compiler-generated sources and pure top-level executable statements are exempt. Files that contain only global imports or assembly attributes declare no type. Run `pwsh -NoProfile -File scripts/Test-CSharpLayout.ps1` from the repository root before submitting changes.
- Organize production files by the capability that owns their behavior. Place value objects and extension methods with that capability. Keep only shared technical contracts and foundations at the project root. Use `Internal` for private implementation details and `Interceptors` for interception boundaries. Interceptors consume capability contracts. Keep provider SDKs in their implementations and keep values independent of I/O. Use one canonical representation per technical concept and distinguish different behaviors by name. Avoid catch-all folders named `Primitives`, `Helpers`, `Utilities`, `Providers`, `Extensions` or `Abstractions`. Test fixture groupings and compiler tooling with dedicated roles are separate from runtime layout. Update references, registration, converters, generators, tests and documentation with each move.
- Read `docs/planning/framework-upgrade-parallel-plan.md` first. It is authoritative for assignment boundaries, claim rules and completion criteria. Claim only the assigned section's Status/Owner/Updated/Notes before implementation; do not edit another worker's claimed section without an explicit handoff.
- Preserve concurrent/user changes. Use `apply_patch` for manual edits. Record actual commands, coverage and remaining gates; do not mark unproven work Complete.
- Serialize builds/tests through `scripts/Invoke-FrameworkTests.ps1`; use single-node builds (`-m:1 -p:BuildInParallel=false`) and coordinate full-suite checks. A normal test pass does not establish coverage.
