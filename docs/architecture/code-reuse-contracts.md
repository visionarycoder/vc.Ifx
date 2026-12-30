---
title: Code reuse requirements and technical contracts v1
doc_type: reference
status: draft
last_updated: 2026-12-29
summary: Provider-neutral technical evidence for behavior discovery and proposed source comparison.
---

# Code reuse requirements and technical contracts v1

A developer needs two answers. Before drafting, which existing behaviors and active claims match the request? Before writing, which parts of the proposed result overlap existing or concurrent work? Ifx supplies evidence for both questions. A complete search with zero candidates cannot grant a write.

This is a contract proposal. The operation names describe observable obligations for future providers. No types, binaries, database products, model endpoints or new packages are delivered by this document.

| Contract | Scope |
|---|---|
| [Roslyn source analysis](../roslyn/source-normalization.md) | Build context, occurrence identity, safe normalization and token accounting |
| [Embeddings](#dual-embeddings) | Behavioral descriptions, profiles, vectors and chunk coverage |
| [Vector storage and indexing](code-reuse-index.md) | Snapshot isolation, durable state, invalidation, reconciliation and recovery |
| [Similarity discovery](#similarity-discovery) | Candidate selection, scoring, evidence and exact location |
| [Acceptance criteria](../testing/code-reuse-acceptance.md) | Independent fixtures and expected effects |

## Responsibility and compatibility

**IFX-01.** Preserve the [infrastructure boundary](root-library-consolidation.md#infrastructure-scope). Shared compiler values belong with [Roslyn Core](../../src/Ifx.Roslyn.Core/Contracts.md). The compiler-facing analysis accepts supplied compilation data. The reporting or consuming host owns file access. The technical runtime owns provider-neutral embedding, indexing, storage and discovery contracts. Exchange detached, immutable records at this boundary. Keep compiler objects, model SDKs and database handles out of public runtime records. An analyzer or generator must never perform model calls, database writes or agent dispatch. A consuming application needs no development index at runtime.

**IFX-02.** Use the reviewed [Lingua 0.12.0 action contracts](https://github.com/visionarycoder/vc.Lingua/blob/034030162263b8f83e0c8f2d9ccd66f0eaf3f42a/docs/code-reuse-actions.md) and [Governance 0.9.0 controls](https://github.com/visionarycoder/vc.Governance/blob/54fc40ab2799498792914058e01211ab0d72a4b7/docs/software-delivery-governance/workflows/clone-detection.md). The host authenticates the actor, binds the request, applies policy and translates evidence into Wire messages. Governance assigns authority. Framework selects and qualifies artifacts. No provider can approve its own work.

| Lingua action | Technical contribution | Decision outside Ifx |
|---|---|---|
| CR-01 RegisterIntent | Validate and encode the proposed behavior without source. | Adopt the work item and register intent. |
| CR-02 SearchIntent | Search intent, symbols, active claims and provisional work. | Route review or record a clear search. |
| CR-03 ReserveCapability | Repeat discovery on a host-supplied consistent view and return its revisions. | Serialize the decision and issue the lease. |
| CR-04 ReleaseReservation | Consume the next claim snapshot and invalidate any cached view of the previous revision. | Release the claim and revoke grants. |
| CR-05 CompareImplementation | Compare actual intent, normalized source, structure and exact content. | Classify drift and enforce holds. |
| CR-06 ReportDuplicate | Supply traceable matches and coverage evidence. | Open a finding and hold. |
| CR-07 ResolveDuplicate | Resolve the reviewed occurrences and check evidence revisions. | Decide reuse, extension, consolidation or distinct behavior. |
| CR-08 AuthorizeWrite | Return evidence for the exact proposal and current view. | Recheck and consume a single-use grant. |
| CR-09 IndexImplementation | Stage the occurrence and complete vector sets. | Verify the event and maintainer assignment. |
| CR-10 ReconcileIndex | Compute differences from the independent inventory. | Independently certify readiness and authorize activation. |
| CR-11 InvalidateIndexEntry | Withdraw affected live entries and return dependency references. | Invalidate affected decisions and schedule repair. |

## Common contract

**IFX-03.** Each operation accepts a request and cancellation signal. Every request carries a contract revision, suite ID, operation ID, request ID, authenticated scope reference, input digest and applicable snapshot and profile references. A mutation also requires the expected revision, current writer fence and an idempotency key. IDs are case-sensitive opaque values. Repeated operations must retain the same field meanings across harnesses. Paths never serve as authority.

A success contains a typed value, input and output digests, evidence references and observed revisions. An error contains a stable reason, affected scope, retry condition and safe evidence reference. A missing result must never appear as a successful empty set. Cancellation propagates. After an uncertain commit, the caller retrieves the receipt before any retry. Only a verified committed effect can return the original receipt. Exceptions, raw text and vectors must not enter generally accessible logs.

| Reason | Condition and recovery |
|---|---|
| `InvalidInput`, `UnsupportedContext` | Reject malformed records or unsupported compilation or profile settings. Correct the request or qualify the missing support. |
| `AccessDenied`, `SensitiveInput` | Stop before disclosure or persistence. Require authorized handling. |
| `UnresolvedSource`, `ProfileMismatch`, `InvalidVector` | Reject ambiguous or stale source, incompatible spaces and invalid vectors. Rebuild the affected evidence. |
| `RevisionConflict`, `RequestConflict`, `EventGap` | No new mutation. Recover current state and reconcile the stream before resubmission. |
| `IncompleteCoverage`, `ProviderUnavailable` | Preserve diagnostics. Withhold complete discovery and publication until coverage returns. |
| `OutcomeUnknown` | Stop dependent operations. Resolve the durable receipt and actual effects before retrying. |

**IFX-04.** The host supplies immutable input records by value or verified reference. SHA-256 identifies raw byte content. For structured inputs use a versioned canonical encoding with ordered fields, length-delimited UTF-8 strings, explicit absent values, ordered arrays and ordinally sorted map keys. Include the schema and field types. Keep logical identity separate from content equality. All participating providers must agree on the exact encoding revision. Changing it invalidates dependent digests. Bind the suite, trust partition and profile to every cache lookup. A cache hit never bypasses access checks.

| Value | Required representation |
|---|---|
| Identity and references | Nonempty opaque strings with ordinal equality. A record reference carries its kind, ID, revision and content digest. |
| Digest | Algorithm identifier and 64 lowercase hexadecimal digits for SHA-256. Hash the canonical bytes without a self-referential digest field. |
| Revision, ordinal, offset, count, sequence and fence | Nonnegative 64-bit integers. Overflow fails the request. Dimensions and required chunk counts must be positive. |
| Coordinates | Fixed-length array of finite numbers in the declared model format and byte order. Transport cannot silently narrow precision. |
| Score | Original numeric value plus comparison value in the profile's fixed decimal scale. An absent channel has no score. |
| Collection | Ordered immutable list. An empty verified list differs from an unavailable input. Required fields cannot default silently. |

## Dual embeddings

**IFX-05.** Every live executable occurrence has separate intent and source sets. Pending intent has only an intent set and cannot satisfy an implementation reference. Independently derive observed behavior from the proposed or existing implementation, resolved contracts and approved evidence. Copying requested intent into the observed record is invalid. Summarization may use an approved model. Preserve the exact input evidence, output, model revision, prompt, decoding settings and review revision. Freeze the resulting record for deterministic replay. A generated summary is evidence for review, never a proof of equivalence.

| Operation | Required input | Result and invariant |
|---|---|---|
| `DescribeBehavior` | Origin (requested or observed), subject, contract, scope, evidence and description profile | Behavior record, provenance and unresolved fields. Observed origin requires verified source evidence. |
| `PrepareRepresentation` | Behavior record or verified source variant, purpose, tokenizer and embedding profile | Input digest, ordered tokens, bounded chunk plan and total input count as defined by the [token contract](../roslyn/source-normalization.md#token-accounting). |
| `Embed` | One prepared representation, pinned encoder and ordered chunk IDs | One validated vector per input chunk, returned by ordinal. Reject missing, extra, duplicated or misattributed outputs. No partial set is eligible. |
| `CompareBehavior` | Registered and observed behavior with compatible field schemas | Per-field agreement, difference or unknown, plus supporting references. Report changed obligations even when vector similarity is high. |

**IFX-06.** The behavior payload contains purpose, input meanings, outputs, preconditions, postconditions, invariants, algorithm constraints, side effects, failures and external dependencies in that order. Use the approved terms and stable references. Explicitly distinguish an empty set from an unknown. A missing material fact or conflicting evidence yields incomplete coverage. Compare canonical obligations by field and stable concept ID. Return unresolved textual differences for independent review. No lexical difference alone establishes a changed business rule.

**IFX-07.** An embedding profile fixes the representation kind, compatible query and document encoder revisions, vector space ID, tokenizer and vocabulary revisions, preprocessing and normalization rules, purpose prefixes, maximum input length, chunk overlap, special tokens, pooling, dimension, number format, metric and score conversion. Record provider revision and capability limits. A dimension match alone cannot establish compatibility. Raw model outputs may vary. Store the representation and vector digests for the exact run. Replaying a decision uses those vectors.

**IFX-08.** Each vector carries representation kind, input digest, profile, chunk ordinal, token interval, dimension and ordered finite coordinates. Reject a wrong dimension, nonfinite value or zero norm for cosine. Apply the declared pooling and vector normalization exactly once. Shared vector bytes may serve identical inputs only inside the same trust partition and compatible profile. Preserve all occurrence bindings. Secret checks precede summarization, tokenization by an external service and embedding. An unapproved endpoint, redacted input that changes behavior or missing authorization cannot yield complete coverage.

## Similarity discovery

**IFX-09.** A discovery view fixes the suite, source baseline, published generation, live invalidations, provisional revisions, active claim revision, access scope, profiles and policy revision. The host supplies the current claims. Return these references with each result. If a required revision changes during evaluation, reject the stale decision basis with `RevisionConflict`. The host must check the basis again when it reserves work or applies bytes.

| Operation | Required input | Result |
|---|---|---|
| `SearchIntent` | View, requested behavior and intent vectors, scope, contract and symbol hints | Matches against registered claims, provisional and accepted intents, contracts, symbols and lexical evidence. No source or source score is required. |
| `CompareProposal` | View, registered behaviors, immutable base and complete prospective tree, occurrence lineage and observed representations | Behavior differences, exact, structural, intent and source matches, coverage and evidence for the whole change. Include fragments, generated output and copies within the same proposal. |
| `ResolveOccurrence` | Authorized view, hit ID, occurrence ID, snapshot and expected digests | Exact source locator and verification record, or a typed failure. Never substitute another overload or a newer revision. |
| `CheckEvidence` | Original receipt, current view and exact candidate digest | Identical basis or ordered list of changed inputs. A difference invalidates reuse of the earlier evidence. |

**IFX-10.** Retain the union of exact, structural, symbol, contract, lexical and qualifying vector matches. Keep each evidence channel separate. Use the strongest chunk pair per occurrence per representation, with lowest query ordinal then lowest stored ordinal on ties. Record the remaining matching spans. Never average intent and source scores. Distinguish the unchanged occurrence, replacement at the owner, verified move, copied body and unresolved lineage. Suppress only the same occurrence at the same revision as a self-hit. A copy at another location remains discoverable.

**IFX-11.** For each representation use its own fixed metric, higher-is-closer conversion, numeric precision, rounding and inclusive threshold. Retain raw and comparison scores. Sort each channel by descending comparison score, then ascending ordinal occurrence or claim ID. Unscored channels sort by ID. Return a separate union keyed by subject kind and ID in ordinal order. Approximate search may suggest candidates. A complete result requires full comparison or equivalent verifiable coverage. Fall back to exhaustive comparison if a cap, truncation or approximate retrieval could omit a match. Otherwise return `IncompleteCoverage`. A page limit controls display only.

**IFX-12.** Every result records the candidate and view digests, resolved and pending counts, searched partitions, source classes, limitations, totals, excluded self-hits, protected-match indicator, scores, evidence kind and authorized locations. A restricted match exposes only an opaque review reference outside its trust partition. Suppress restricted counts, scores, content, paths and identities. If protected scope cannot be evaluated, report incomplete coverage. A verified zero requires complete coverage and no candidate, restricted signal or pending conflict. No result declares reuse legal, releases a hold or writes a file.
