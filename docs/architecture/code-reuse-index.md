---
title: Vector storage and index maintenance contract v1
doc_type: reference
status: draft
last_updated: 2026-12-29
summary: Technical requirements for durable vector records, consistent discovery views and recovery.
---

# Vector storage and index maintenance contract v1

This proposal defines the storage behavior required by [code reuse discovery](code-reuse-contracts.md). It prescribes logical records and observable effects. A provider may choose its physical schema. The store never determines ownership or grants a source write.

## Logical records

**IFX-20.** Every key includes a suite and trust partition. A generation ID selects an immutable published view. A staging revision advances under an expected revision and writer fence until sealed. The protected host controls activation. The following record names identify logical tables or equivalent provider structures.

| Record | Unique key within the partition | Required contents |
|---|---|---|
| Store manifest | Store ID and schema revision | Contract revision, capabilities, supported numeric formats, limits, model space IDs, encoding and migration history |
| Generation | Generation ID | Parent, inventory digest, source revisions, profile set, event watermark, expected counts, manifest digest, staging or sealed state |
| Active view | Publication scope | Published generation, publication revision, live withdrawal revision, provisional revision and required stream positions |
| Occurrence | Generation and occurrence ID | Complete [source locator](../roslyn/source-normalization.md#identity-and-source-location), lineage, dependencies, original and normalized input digests, fragment ownership and accepted or provisional classification |
| Behavior | Description revision | Canonical fields, contributor evidence, origin, description profile and input digest |
| Vector set | Generation, occurrence, representation kind and profile revision | Description or source input reference, expected chunk count, token count, model space, encoding, dimension and set digest |
| Chunk | Vector set key and zero-based ordinal | Token interval, original source mapping when applicable, vector payload or immutable payload reference, payload digest, pooling, metric and input token cost |
| Pending intent | Claim revision and claim ID | External intent, scope, active interval and intent vector reference. No source occurrence is implied. The host owns the claim. |
| Change and receipt | Stream and sequence, also unique by stream and event ID | Expected and resulting revisions, before and after digests, affected subjects, operation, request digest, result and receipt reference |
| Checkpoint | Stream ID and target generation | Last contiguous sequence, event digest, revision and writer fence |
| Withdrawal | Live view revision and occurrence ID | Superseded occurrence, triggering event, affected representations and dependent evidence references |
| Reconciliation | Generation, watermark and independent inventory digest | Missing, extra, changed and incompatible records, unresolved coverage, observed counts and comparison digest |

**IFX-21.** A live executable occurrence requires exactly one complete set of each kind under its selected profiles. Each chunk belongs to one set. Logical deduplication of payload bytes cannot collapse locations. An identical body in two projects retains two resolvable occurrences and separate evidence. Reject orphan chunks, duplicate ordinals, wrong dimensions, unbound source spans and invalid payload digests. A generation may reuse immutable prior records only when its manifest provides complete generation-specific bindings.

Metadata and vector payloads may use separate stores only if readers cannot observe mixed generations. An uncommitted vector, missing payload, stale cache or orphaned external reference prevents activation. Use a single atomic publication point over verified immutable contents. Readers must never observe a partially replaced set.

## Provider operations

**IFX-22.** Apply the [common request and failure contract](code-reuse-contracts.md#common-contract) to every operation. Technical mutations require the host's current authority reference and writer fence. Reads require an authorized view. These operation contracts do not add endpoints to a consuming application.

| Operation | Required request fields | Success result and boundary |
|---|---|---|
| `Initialize` | Store ID, schema revision, required capabilities, encoding and profile limits | Manifest and current revision. Identical initialization preserves data and checkpoints. Reject an incompatible existing store before mutation. |
| `BeginGeneration` | Parent view, source inventory, ordered stream positions, profile set and target ID | Isolated staging generation. No live pointer change. |
| `StageOccurrence` | Generation, expected checkpoint, event, locator, behavior, evidence and both complete sets | One durable occurrence receipt and next checkpoint. All required records and the checkpoint commit together. |
| `WithdrawOccurrence` | Expected live revision, checkpoint, superseding event, occurrence and expected digest | Durable withdrawal, invalidated evidence references and checkpoint. Exclude both kinds from live discovery. Preserve historical lookup. |
| `SealGeneration` | Staging ID, expected staging revision, completed inventory, watermark and expected manifest digest | Immutable manifest and payload references. Reject further staging into this generation. Corrections require a new staging revision under a new generation ID. |
| `ReadView` | Authorized partition, publication scope and expected revisions | Immutable view with effective withdrawals, provisional evidence, required streams and freshness. Keep unknown coverage explicit. |
| `FindCandidates` | View, evidence channel, compatible vectors or fingerprints, filters, threshold, completeness requirement and optional cursor | Ordered matches, original input and view references, comparison counts, coverage and continuation. A cursor cannot cross a view or query revision. |
| `ReadOccurrence` | Generation, occurrence ID, requested fields and access scope | Full location, evidence and lineage or a protected result. No lookup by unqualified method name. |
| `Reconcile` | Sealed staging manifest, independent inventory, profiles and common watermark | Stable differences by record kind and ordinal key. Produce evidence only. An unequal inventory is a successful comparison with differences. |
| `Activate` | Expected active revision and fence, sealed manifest, current watermark, independent readiness and host authorization references | One atomic switch and durable receipt. Reject stale prerequisites. Never overwrite a newer publication. |
| `ReadReceipt` | Partition, stream and event or request identity | Verified prior outcome or explicit absence. An unavailable store leaves the outcome unknown. |
| `ReadHealth` | View, observed stream positions, configured limits and supplied observation time | Current lag, gaps, pending failures, coverage counts, profile drift and last reconciliation. No policy decision. |

The [file and object storage contracts](../../src/Ifx/Storage/Contracts.md) may carry immutable artifacts. The existing [SQLite revision store](../../src/Ifx/Storage/Sqlite/SqliteRevisionStore.cs) provides journal, receipt, fence and publication mechanisms. Reuse those semantics where compatible. Neither interface alone satisfies atomic vector publication, profile-aware retrieval or coverage verification. No vector database vendor or storage extension is selected.

## Baseline and changes

**IFX-23.** Capture a complete source inventory and event watermark before extraction. Include every registered repository, branch, workspace overlay, generated output and approved dependency. Partition accepted and provisional work. Report each occurrence as indexed, declaration only, approved exclusion with evidence, or unresolved. Check historical duplicate groups separately from authorization. Replay queued events through a fixed cutover position. Seal the manifest and compare it with a separately obtained source inventory at that position. Require matching digests and counts, no gaps, no orphan bindings, no profile drift and no unresolved required source. An empty inventory needs independent confirmation. Activation must recheck every input revision.

**IFX-24.** Within a stream, only the next contiguous event may advance the checkpoint. Serialize conflicting updates by expected revision. Reject an obsolete fence before any effect. The same event identity and digest return the prior effect with no duplicate mutation. Conflicting reuse yields `RequestConflict`. A skipped sequence yields `EventGap`. A fresh correlated receipt for an already processed event must reference the existing effect. Sequence and event identity checks precede new writes. During uncertainty, resolve the receipt and actual contents before retry.

For baseline loading, assign stable import event identities in inventory order on a separate stream. For a change with multiple occurrences, bind an ordered set of child events to one change ID and expected child count. Never advance the enclosing change watermark until every child effect is durable. A crash after a child commit must not repeat that effect or expose half a change as complete.

| Source change | Required maintenance |
|---|---|
| Add | Stage a complete occurrence and both representations. Mark pending proposals as provisional. |
| Edit or replace | Withdraw affected live entries before staged replacements can be relied upon. Use ordered withdrawal and replacement events. Recheck whole bodies, fragments, callers and dependencies. |
| Move, rename or change overload | Retire the old locator. Resolve the new path, symbol, context and callers. Reuse unchanged vector payloads only under identical input and profile digests. |
| Change documentation, contract, build symbols, references or generator | Recompute affected behavior and binding information even if the method bytes did not change. Expand the assessment to the full scope when dependencies are unknown. |
| Delete, revert, abandon or retire a branch | Remove obsolete active bindings. Preserve history subject to retention. Restore only occurrences in the resulting snapshot. |
| Merge, rebase or switch worktrees | Compare the resulting inventory to the live basis. Include parallel work. Rebuild affected views and reject old cursors. |
| Change model, tokenizer, transformation, dimension, schema or policy | Isolate incompatible spaces. Rebuild affected representations or revalidate unchanged inputs in a new generation. Require fresh independent evidence before activation. |

**IFX-25.** Signal changed scope immediately, including events observed outside the normal writer. No discovery result for the affected scope may claim completeness during withdrawal, lag beyond the approved limit, a stream gap, stale claims, incompatible profiles, missing coverage or a failed publication. Independent unaffected scopes may remain available only when isolation is proven. Reconcile on startup, before integration, after gaps, after restore and at the configured interval. Report the original content digests, dependency revisions and stream positions to support independent reproduction.

**IFX-26.** An interrupted stage leaves either the old state or the entire new receipt and its effects. An interrupted activation leaves one readable complete generation. On restart, the host must acquire the current fence, verify the last checkpoint, recover event outcomes and reconcile before resuming. Restore from a compatible backup only after verifying its manifest and payload digests. Replay intervening changes and requalify the resulting view. Never revive expired grants or claims from a backup. Retire unreferenced bytes only after retention obligations, evidence links and live reader references have been checked.

**IFX-27.** Restrict content, embeddings, search results, backups, caches and logs to the approved partition. The storage provider must enforce scope before retrieval and again before returning evidence. A protected match cannot disclose a remote path, identity, count or vector. Use the host's opaque review reference or return incomplete coverage. Deny unapproved model and storage destinations. Retain and purge derived data under the same source access and retention decisions.

[Acceptance criteria](../testing/code-reuse-acceptance.md) cover initial load, incremental maintenance, competing writers, interrupted publication and retrieval.
