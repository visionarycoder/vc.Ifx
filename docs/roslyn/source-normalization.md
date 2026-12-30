---
title: Roslyn source normalization and token accounting v1
doc_type: reference
status: draft
last_updated: 2026-12-29
summary: Preserve C# semantics and exact source locations while minimizing embedding input tokens.
---

# Roslyn source normalization and token accounting v1

This proposed contract extends the [code reuse requirements](../architecture/code-reuse-contracts.md). The input is a project snapshot. The output is comparison evidence. Original files, formatting and build outputs remain unchanged.

## Compiler boundary

**IFX-13.** [SourceEvidence](../../src/Ifx.Roslyn.Reporting/SourceEvidence.cs) supplies path, text and symbols. [SourceMetrics](../../src/Ifx.Roslyn.Reporting/SourceMetrics.cs) excludes generated metrics and uses a reporting-specific compilation. That exclusion must not propagate to reuse analysis. The host must supply the actual language version, target framework, compiler version, nullable settings, defines, references, imports, analyzer and generator inputs, generated trees, assembly identity, project revision, path mapping and source encodings. Retain distinct contexts for linked files, targets and conditional branches. Omitted required contexts prevent a complete result.

| Operation | Input | Output and failure rule |
|---|---|---|
| `ExtractOccurrences` | Verified project snapshot, complete compilation contexts and inventory | Ordered source occurrences and an inventory of declarations, fragments, generated origins and unsupported items. Invalid source or unresolved required binding prevents complete coverage. |
| `BuildVariants` | Occurrence, original compiler trees and normalization profile | Original, conservative and compact comparison texts with range maps and rejection reasons. The original text remains available. |
| `CheckEquivalence` | Original and transformed compilations and source mapping | Per-context evidence and a safe, rejected or uncertain result. Only safe transformations enter cost selection. |
| `SelectVariant` | Safe variants and the same pinned input profile | Selected representation, chunk plan, all measured counts, rejected forms and total savings. |
| `Fingerprint` | Bound occurrence and structural rule revision | Exact content digest and independent structural fingerprints for full bodies and overlapping statement ranges. |

## Identity and source location

**IFX-14.** Capture methods, constructors, operators, accessors, expression bodies, local functions, lambdas, initializers and top-level executable statements. Retain relationships to enclosing declarations. Report signatures with no body as declarations, never as implemented behavior. Link partial declarations to the implementing part. Preserve generated bodies and their source generator or template. Handle non-C# inputs through qualified language providers. A silent skip is invalid.

An occurrence ID identifies one location in a verified snapshot and build context. A separate lineage reference may connect earlier occurrences. Neither a vector ID nor a content digest alone identifies a location. The [index](../architecture/code-reuse-index.md) must resolve a hit to all of the following fields.

| Record | Required fields |
|---|---|
| Repository | Suite, stable repository ID, canonical locator, commit or retained snapshot ID, base commit and overlay digest for uncommitted work |
| Project | Repository-relative project path, assembly, language, build context ID and generated origin if applicable |
| Physical source | Case-preserved relative folder, filename including extension, full repository-relative path, encoding, raw file digest and method text digest |
| Logical source | Full declared namespace or explicit global marker, nested type chain, member kind and name, generic arity, explicit interface, parameter types and passing modes, return type and fully qualified symbol identity |
| Range | Whole declaration and body spans, fragment span when applicable, containing occurrence and original source map. Anonymous bodies also carry a stable enclosing symbol and syntax position. |

Paths use forward slashes without a drive or parent traversal. Folder plus filename must equal the stored path. A generated tree without a physical file needs a stable virtual path and retrievable immutable source. A resolver maps the repository ID to an authorized checkout root or retained snapshot. It verifies containment after resolving aliases, snapshot, file digest, symbol, span and body digest. Never derive a namespace from a folder or rely on a line number alone.

Physical offsets count UTF-16 code units from zero. Start is inclusive and end is exclusive. Lines and columns start at one. A surrogate pair counts as two code units. Use the physical tree for lookup and retain mapped locations separately. Hash the complete file as supplied and the declaration text as UTF-8 without a byte order mark, preserving original line endings. Store a source map from normalized token ranges back to original token spans. Keep prefix, padding and model-only tokens outside the source map.

## Safe comparison text

**IFX-15.** Obtain each occurrence from the original Roslyn tree, including its declaration, signature and complete body. Capture documentation and relevant comments for intent analysis before transformation. Apply the following variants in a fixed order.

| Variant | Allowed transformation |
|---|---|
| Original | Preserve the supplied text verbatim. |
| Conservative | Remove only proven redundant indentation, trailing whitespace and blank lines outside sensitive regions. Preserve token separators. |
| Compact | In addition, remove dispensable trivia and ordinary comments proven irrelevant to behavior. Retain a separator when removing it could join tokens. |

An implementation must operate on Roslyn tokens and trivia. Preserve token kind, spelling, order, identifiers, constants, control flow and exception handling. Protect raw, verbatim and interpolated strings, character literals, directives, disabled text, documentation needed by tooling and behavior-sensitive comments. Never compact inside a literal. Use separate structural fingerprints for identifier-independent comparisons. No token renaming is allowed in the embedding variants.

**IFX-16.** Reparse each transformed occurrence in its enclosing compilation under every applicable context. Compare directive branches, binding targets, overloads, types, conversions, constant values, diagnostics, operations and control flow. Include effects on surrounding code and generated output, including caller line numbers and captured argument expressions. Ignore a changed physical span only when its map is complete and location has no observable effect. Reject a changed outcome. If equivalence is uncertain, exclude that variant. Use the original when no transformation qualifies. An invalid original cannot become valid by fallback.

**IFX-17.** Fingerprint structural evidence independently of embedding cost. Preserve operator order, literals, type and member bindings, branching, calls, exception paths and side effects. A qualified comparison profile may assign stable ordinals to locally bound identifiers with consistent use sites. Keep shadowed declarations distinct. Record the rule version, original span and evidence kind. Compare both whole bodies and overlapping fragments. A fingerprint never authorizes deletion or extraction.

## Token accounting

**IFX-18.** For each representation, tokenize the complete text once with the pinned tokenizer. Let L be the maximum input tokens, H the fixed reserved overhead per chunk and O the overlap in content tokens. The payload capacity C equals L minus H. Require C greater than zero and 0 ≤ O < C. For variable overhead the profile must define a deterministic capacity bound plus the actual count per chunk. No request may exceed L.

For N positive content tokens, start at zero. End at the smaller of start plus C and N. Unless this is the final chunk, a source profile may choose the last complete statement boundary strictly beyond start plus O and no later than that end. Fall back to the full window when no such boundary exists. Continue at end minus O until end equals N. Intent uses full windows. Record ordinal, half-open interval and actual input count for each chunk. Verify continuous coverage, exact overlap, forward progress and the final token. Reject an empty required payload or silent truncation.

**IFX-19.** Sum actual model input counts across chunks, including all purpose prefixes, special tokens, charged padding and repeated overlap. Use identical model settings across variants. Select the lowest total among qualified variants. On ties prefer original, then conservative, then compact. Record the original total minus selected total. A negative saving or missing original cost is a failed comparison. A profile must reduce total input on the qualification whitespace corpus with no lost mandatory detection. There is no required savings percentage on other material.

[Acceptance criteria](../testing/code-reuse-acceptance.md) separate deterministic token and syntax cases from model qualification.
