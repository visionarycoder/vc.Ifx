# Repository Instructions

## Agent harness entry points

Codex, Claude Code, and Gemini CLI startup hooks direct agents to this file and [.agents/README.md](.agents/README.md). OpenCode loads this root `AGENTS.md` natively. The hook definitions are in `.codex/hooks.json`, `.claude/settings.json`, and `.gemini/settings.json`.


## Scope and precedence

These are the maintenance instructions for vc.Ifx. Apply the current assignment and owner decisions first. Use the active plan for claims and evidence, the solution and project files for membership and target frameworks, global.json for SDK selection, Directory.Build.props and Directory.Build.targets for language and coverage, and Directory.Packages.props for dependency versions. Scoped guidance refines these rules only within its declared files. Examples, archived project names and historical verification reports cannot override the current baseline. Stop affected work and report unresolved conflicts.

During a governed application assignment this repository is read-only. Follow the suite’s adopted Governance revision, Scribe procedure, specialist assignments and independent testing rules. A skill or local maintenance checklist grants no suite write authority.

## Maintenance baseline

Require [instruction consistency](https://github.com/visionarycoder/vc.Governance/blob/1ce2b60667f7a111ee61e7453d8c6548d0e68d2b/docs/software-delivery-governance/work/work-acceptance.md#instruction-consistency) for every candidate. Run `npm run instructions:check` locally. Use `npm run instructions:check -- <path-to-vc.Agentic>` for the coordinated check against the checkout pinned in [publish.yml](.github/workflows/publish.yml). Review affected guidance against the implementation. Record the paths or no-impact rationale, candidate commit and successful CI link before acceptance. Resolve contradictions and rerun after any change.

- Core runtime and provider code live under `src/Ifx` by capability and compile into the single `Ifx` project, assembly, and package. `Ifx` targets `net10.0` and `net10.0-windows`. Only the Windows target includes `Messaging/Msmq` and its package dependency. Roslyn contracts, analyzers, generators, and code fixes remain separate projects. Reporting owns file I/O.
- Analyzers, generators, code fixes and reporting reference the shared compiler project `Ifx.Roslyn.Core`. Verify the project inventory and references with `python scripts/Test-ProjectHierarchy.py`.
- Place shared artifacts in their immediate owning namespace and folder. Do not introduce Abstractions folders or namespace segments in production source.

- Apply Juval Lowy's Volatility-based Decomposition (VBD), modern software practices, and concise communication. Document deliberate compatibility exceptions.
- Use the stable SDK selected by global.json and the shared C# language version. The verified shared baseline is SDK 10.0.401 / C# 14.0. Do not enable preview implicitly; honor any newer explicit user decision and keep shared settings and docs consistent.
- Root production namespaces at `vc.` and follow the owning project and capability. Use file-scoped namespaces and unprefixed identifiers. Do not use underscore-prefixed identifiers.
- Use the exact project RootNamespace followed by the case-sensitive directory segments below the project. When moving a file, update its namespace, imports, qualified references, generators and metadata lookups in the same change. Start owned namespaces with `vc.`. Use one file-scoped namespace and one top-level type per C# file. Nested declarations stay with their owner. Name the file after the type, ignoring generic parameters when it is the only type of that name in its namespace. If different arities coexist, keep the non-generic name and suffix each generic filename. Use `Identity.cs` and `IdentityOfT.cs` for `Identity` and `Identity<T>`. For multiple parameters use their declared names joined by `And`, as in `QuerySpecOfTAndTResult.cs`. Re-evaluate siblings on addition or removal. Only actual partial declarations may use a descriptive suffix such as `Identity.Serialization.cs`. Keep a primary file for the type. Compiler-generated sources and pure top-level executable statements are exempt. Files that contain only global imports or assembly attributes declare no type. Run `pwsh -NoProfile -File scripts/Test-CSharpLayout.ps1` from the repository root before submitting changes.
- Read `docs/planning/framework-upgrade-parallel-plan.md` first. It is authoritative for assignment boundaries, claim rules and completion criteria. Claim only the assigned section's Status/Owner/Updated/Notes before implementation; do not edit another worker's claimed section without an explicit handoff.
- Preserve concurrent/user changes. Use `apply_patch` for manual edits. Record actual commands, coverage and remaining gates; do not mark unproven work Complete.
- Serialize builds/tests through `scripts/Invoke-FrameworkTests.ps1`; use single-node builds (`-m:1 -p:BuildInParallel=false`) and coordinate full-suite checks. A normal test pass does not establish coverage.
