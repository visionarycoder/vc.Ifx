# Repository Instructions

## Agent harness entry points

Codex, Claude Code, and Gemini CLI startup hooks direct agents to this file and [.agents/README.md](.agents/README.md). OpenCode loads this root `AGENTS.md` natively. The hook definitions are in `.codex/hooks.json`, `.claude/settings.json`, and `.gemini/settings.json`.


- Runtime and provider sources live under `src/Ifx` and compile into the single `Ifx` assembly and package. `Ifx` targets `net10.0` and `net10.0-windows`. MSMQ code and its package reference are Windows-target-only. Analyzers, generators, code fixes, and reporting reference `Ifx.Roslyn.Core`. Reporting owns file I/O.
- Roslyn child projects reference their shared parent. The integration source groups are not projects and are compiled by Ifx. Verify the project inventory and references with `python scripts/Test-ProjectHierarchy.py`.
- Place shared artifacts in their immediate owning namespace and folder. Do not introduce Abstractions folders or namespace segments in production source.

- Apply Juval Lowy's Volatility-based Decomposition (VBD), modern software practices, and concise communication. Document deliberate compatibility exceptions.
- Target the latest stable .NET and its current stable C# features. The verified shared baseline is SDK 10.0.401 / C# 14.0. Do not enable preview implicitly; honor any newer explicit user decision and keep shared settings and docs consistent.
- Do not use underscore-prefixed identifiers.
- Read `docs/planning/framework-upgrade-parallel-plan.md` first. It is authoritative for assignment boundaries, claim rules and completion criteria. Claim only the assigned section's Status/Owner/Updated/Notes before implementation; do not edit another worker's claimed section without an explicit handoff.
- Preserve concurrent/user changes. Use `apply_patch` for manual edits. Record actual commands, coverage and remaining gates; do not mark unproven work Complete.
- Serialize builds/tests through `scripts/Invoke-FrameworkTests.ps1`; use single-node builds (`-m:1 -p:BuildInParallel=false`) and coordinate full-suite checks.
