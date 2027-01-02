---
title: "Ifx.Roslyn.CodeFixes"
doc_type: readme
status: active
last_updated: 2027-01-02
---

# Ifx.Roslyn.CodeFixes

> Current project ownership: Ifx.Roslyn.CodeFixes. Public namespaces use the `vc.Ifx` root beginning with version 2.0.
> Earlier project paths and packaging commands below are historical; see
> [current ownership](../../docs/architecture/root-library-consolidation.md).


Reviewed code actions for vc.Ifx analyzers and selected upstream diagnostics.
This Roslyn component targets `netstandard2.0` and C# 14. It consumes diagnostic
metadata; it never emits duplicate CA/CS diagnostics or infers application policy.

## Installation Contract

Install `vc.Ifx.Roslyn.Analyzers` alongside `vc.Ifx.Roslyn.CodeFixes` to receive
`VC` diagnostics and their available fixes. The analyzer package emits the
diagnostics and the code-fix package supplies the actions.
CA1062 still comes from the host's Microsoft.CodeAnalysis.NetAnalyzers installation.

Only `Ifx.Roslyn.CodeFixes.dll` and its private `Ifx.Roslyn.Core.dll` ship as compiler
extension binaries. The unused analyzer project reference and bundled analyzer DLL
were removed after package consumers demonstrated duplicate VC1000 diagnostics
when both packages were installed. Existing CodeFixes-only users who relied on that
implicit analyzer must add the separate package. Provider APIs and actions are unchanged.

## Diagnostic Debt Fixes

`DiagnosticDebtCodeFixProvider` supports:

- `VC1000`: inserts a `Tracked-by:` scaffold inside an ordinary line/block comment
  referencing a recognized CA, CS, VC or legacy IFX ID. XML documentation is left for manual editing.
- `VC1001`: adds justification to an existing active disable pragma or a resolved
  framework `SuppressMessage`/`UnconditionalSuppressMessage` attribute. Attribute
  edits preserve argument syntax; no new suppression or wider scope is introduced.

The generated text uses `TODO` deliberately. A generic code fix cannot know whether a diagnostic should be fixed, tracked, or intentionally suppressed, so it creates a clear review point instead of silently hiding the issue.

## Fix-All

Diagnostic debt actions support document, project and solution scopes with stable
equivalence keys and deduplicated edits. Several IDs on one comment/pragma receive
one scaffold. Existing markers are not duplicated or silently replaced. Cancellation,
encoding and line endings are preserved.

## Reviewed Single Actions

- `CA1062`: explicitly insert `ArgumentNullException.ThrowIfNull` for the sole
  non-optional, non-nullable reference parameter of a public synchronous block-bodied
  method. Reject ref parameters, iterators, directives, existing guard-shaped code,
  unresolved parameter types and runtimes without the guard API. Null-input behavior
  changes deliberately, so no Fix All is offered. The SDK's actual analyzer is tested.
- `VC0005`: reorder separate single-attribute lists containing only resolved ASP.NET
  `Authorize`, `AllowAnonymous`, `Route` and `ApiController` attributes. Metadata order
  changes require review. Preserve list trivia; reject directives, documentation
  trivia, unknown attributes and combined lists. Never remove scope/authorization.

## Legacy Compatibility

Fifteen legacy provider types remain constructible but are no longer exported and
offer no actions. Their old blanket suppressions, syntax-only API rewrites and
duplicate upstream fixes were unsafe. In particular, CA2207 concerns struct static
initialization, not enum zero values; the old enum rewrite is withdrawn, not relabeled.
Use upstream fixes where available and review domain-specific decisions manually.

The repository support matrix `docs/roslyn/code-fix-support-matrix.md` records every
provider, diagnostic source, retirement reason, risk and test boundary.

## Verification

Run the serialized whole-module gate from the repository root:

```powershell
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -CoveragePackage Ifx.Roslyn.CodeFixes -TestSourceScope Roslyn/CodeFixes -WarningsAsErrors
```

The scoped suite uses real C# compilations, stable debt diagnostics, SDK CA1062,
multi-document/project Fix All, no-action and cancellation cases. Scope results
are not a claim that the full repository or final packaged artifacts passed.
The unit-test project directly references Analyzers for the debt test harness; it
is not a CodeFixes production dependency. Source-only test selection intentionally
retains that explicit test reference instead of selecting only CodeFixes references.

Packaged installation/discovery regression:

```powershell
pwsh -NoProfile -File scripts/Invoke-FrameworkTests.ps1 -BuildOnly -Project scripts/packaging/CompilerHostSmoke.proj -WarningsAsErrors
```
