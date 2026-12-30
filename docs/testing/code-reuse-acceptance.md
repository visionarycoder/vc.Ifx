---
title: Code reuse contract acceptance criteria v1
doc_type: reference
status: draft
last_updated: 2026-12-29
summary: Deterministic fixture inputs, expected results and qualification evidence for technical providers.
---

# Code reuse contract acceptance criteria v1

These are required observations for future implementations of the [technical contracts](../architecture/code-reuse-contracts.md), [Roslyn analysis](../roslyn/source-normalization.md) and [index operations](../architecture/code-reuse-index.md). No row records a completed runtime test.

## Test basis

The independent test owner fixes all fixture bytes, input revisions, identities, scopes, logical times and expected outputs before a run. Each row starts with a fresh fixture unless it specifies a sequence. Run every variant independently. For each rejection, require the indicated reason or evidence and zero unintended effects on source, live records, claims, grants and checkpoints. No technical operation may approve a disposition or authorize a write.

- Suite S contains repositories A and B. Each has one accepted method, A1 or B1, at a different relative path. Both have identical bodies. A1 uses namespace `Example.Accounting`, nested type `Outer.Calculator`, method `Round(decimal)` and path `src/Services/Amounts.cs`. Add overloads only where specified. Both checkouts have distinct roots.
- The requested behavior rounds a decimal once to two places with ties to even. The expected values for 1.225 and 1.235 are 1.22 and 1.24. A different rule rounds midpoint values away from zero. Pending intent P1 has no source. No claims exist unless the case adds one.
- For storage tests, each accepted method fits one chunk per kind. Start at generation G1, active revision 1, fence 7 and checkpoint 10. A healthy snapshot has two occurrences, four complete vector sets and four chunk bindings. A shared physical payload never reduces these logical counts.
- For token tests use a fixed tokenizer transcript. L is 8, H is 2 and O is 2. Content capacity is 6. Unless specified, no statement boundary shortens a chunk. Token costs include all actual overhead.
- For scoring tests use separate two-dimensional intent and source spaces. Within each space use cosine, query (1, 0), a higher-is-closer scale and a threshold of 0.800. Round once to three decimal places using nearest with ties to even. Keep unrounded scores. IDs sort ordinally. Explicit score fixtures test the decision rule independently from vector arithmetic.
- Supply the same evidence and allocated identifiers to each provider. Vary enumeration, batch and completion order. Ordered output records, digests, error reasons and durable effect counts must match. Store nondeterministic run metadata separately.

## Compiler and token cases

| ID | Requirement | Input and operation | Required observation |
|---|---|---|---|
| CA-01 | IFX-01, 13 | Analyze the supplied trees with file, network and storage access denied to compiler code. Include one generated method. | Analysis succeeds in memory. Both handwritten and generated occurrences remain visible. Zero external effects. |
| CA-02 | IFX-13, 14 | Resolve a linked file under two targets that select different conditional bodies. Omit the second target, then submit a syntax error in the original. | Two distinct build contexts in the complete run. Missing context and invalid original each prevent full coverage. No fallback silently accepts either failure. |
| CA-03 | IFX-14 | Add an integer overload, explicit interface member, local function, lambda and partial method with one implementing part. Resolve A1 from both roots. | A1 resolves to the same decimal overload and physical span. Each nested body has its own identity. The partial declaration supplies no second implementation. |
| CA-04 | IFX-14 | Resolve a generated virtual source and a file with a surrogate pair before the target. Separately change the file digest or supply a parent traversal. | Retrieve the verified retained tree. Count the pair as two UTF-16 units. Return `UnresolvedSource` for changed bytes and `InvalidInput` for traversal. |
| CA-05 | IFX-15, 16 | Supply raw, verbatim and interpolated strings, a whitespace character literal, conditional directives, disabled text and adjacent plus tokens separated by whitespace. | Preserve every protected value, branch and token kind. Reject any variant joining two plus tokens into an increment operator. Original file digest is unchanged. |
| CA-06 | IFX-16 | Change a caller line number, captured argument expression, overload binding or generated output through compaction. Make conservative cleanup uncertain. | Exclude both unsafe and uncertain candidates. Select original text even if it has the highest cost. |
| CA-07 | IFX-17 | Rename consistently bound locals under a fixed ordinal profile. Then change a literal, operator, shadowed binding or call order separately. | Local rename retains the structural fingerprint and changes the exact digest. Each semantic variation changes the affected fingerprint. |
| CA-08 | IFX-18 | Prepare 6, 7 and 15 content tokens. | Intervals are [0,6), then [0,6) and [4,7), then [0,6), [4,10), [8,14) and [12,15). Total costs are 8, 13 and 29 respectively. |
| CA-09 | IFX-18 | Prepare 11 tokens with a statement boundary at 5 only. Separately use an overlap of 6, omit the final chunk or provide an empty payload. | Intervals are [0,5), [3,9), [7,11). Costs sum to 21. Invalid overlap and empty payload give `InvalidInput`. A lost tail gives `IncompleteCoverage`. |
| CA-10 | IFX-19 | Supply safe final totals in original, conservative and compact order of (100,83,91), (80,80,84), (70,75,73) and (50,40,40). | Choose conservative, original, original and conservative. Aggregate savings equal 27 tokens. A compact form with a lower raw character count gets no preference. |

## Representation and discovery cases

| ID | Requirement | Input and operation | Required observation |
|---|---|---|---|
| CA-11 | IFX-02, 05, 06 | Search a paraphrased intent before source exists. Seed one accepted match and matching pending P1. | Return two distinct subjects with intent evidence. P1 has zero source scores and cannot resolve to an accepted implementation. No claim is issued by Ifx. |
| CA-12 | IFX-05, 06 | Submit a candidate using ties away from zero. Also submit requested text as observed evidence without a source reference. | Flag the rounding obligation difference, including the 1.225 case. The unsupported observed description fails with `InvalidInput`. An unknown material rule yields incomplete coverage. |
| CA-13 | IFX-07, 08 | Supply valid embeddings in reversed batch order. Repeat with missing, repeated or foreign chunk IDs, nonfinite coordinates, wrong dimensions and zero cosine norm. | Restore ordinal order for valid outputs. Missing coverage fails. Invalid coordinates or dimensions give `InvalidVector`. No invalid batch creates a publishable set. |
| CA-14 | IFX-04, 07 | Query the source space with an intent vector of the same dimension. Change only the tokenizer revision on a second run. | Incompatible query returns `ProfileMismatch`. Both changes prevent reuse of incompatible cached vectors. |
| CA-15 | IFX-09, 10, 11 | Score A1 (4,3), B1 (8,6) and C1 (1,0). Include D1 (3,4) with an exact fragment hit in another channel. | Vector order is C1, A1, B1. Retain both 0.800 ties. D1 scores 0.600 and remains in the union through its fragment evidence. |
| CA-16 | IFX-10, 11 | Supply raw decimal scores 0.7994, 0.7995, 0.8005 and 0.8010. Give the last occurrence two equally strong chunks. | Comparison scores are 0.799, 0.800, 0.800 and 0.801. Three occurrences qualify. Choose the lowest tied ordinal and retain the other span. |
| CA-17 | IFX-09, 10 | Compare A1 against itself, a second copy in the proposal, a verified move and a duplicate assembled across edits. | Exclude only the unchanged self-hit. Distinguish the move by lineage and removal. Report both new copies with source locations. |
| CA-18 | IFX-09, 11, 12 | Limit retrieval to one candidate when two qualify. Repeat without a complete fallback and with a cursor from another revision. | The fallback recovers both hits before display paging. Without coverage return `IncompleteCoverage`. Reject the cross-view cursor with `RevisionConflict`. |
| CA-19 | IFX-09, 12 | Search with no hits, then add a protected match, then remove access to the comparison service. | Only the first result is a verified zero. The second carries an opaque review reference without identifying details. The last cannot claim a complete search. |
| CA-20 | IFX-02, 09, 12 | Change only the active claim revision, generation, scope, policy or candidate digest after comparison. | Each run invalidates the previous decision basis and names the changed field to the authorized host. No successful comparison directly changes source. |

## Durability and recovery cases

| ID | Requirement | Input and operation | Required observation |
|---|---|---|---|
| CA-21 | IFX-20, 21, 22 | Initialize twice, reuse identical payloads in A and B, then try an incompatible schema. | Two resolvable locations, four sets and four bindings. Reinitialization preserves all receipts and positions. Reject the incompatible schema before any change. |
| CA-22 | IFX-21, 22, 23 | Reconcile equal counts with one wrong input digest. Separately inject an orphan, wrong ordinal, extra entry and missing vector payload. Attempt to stage another entry after sealing a valid generation. | Each corrupt candidate fails validation or differs from the independent inventory. No invalid generation activates. The sealed manifest rejects mutation. Prior live content is unchanged. |
| CA-23 | IFX-23, 24 | During baseline capture add C1 at sequence 11 and delete B1 at 12. Deliver each event twice. | At cutover the exact inventory is A1 and C1 with four chunk bindings, checkpoint 12 and two logical effects. A clean rebuild has identical content and locations. |
| CA-24 | IFX-03, 24 | Offer 12 before 11. Commit 11, lose the response, read the receipt and replay 11 with identical then different bytes. | `EventGap` leaves checkpoint 10. A single effect advances to 11. Identical replay reuses it. Conflicting reuse returns `RequestConflict` with no second effect. |
| CA-25 | IFX-22, 24 | Race two publications against revision 1. Advance the writer fence from 7 to 8 and submit a late mutation with fence 7. | Exactly one activation advances the revision to 2. Reject the stale publisher and fenced writer. Neither overwrites the winner. |
| CA-26 | IFX-23, 25 | Move A1 with unchanged body. Interrupt after withdrawal. Resume with the replacement event and independent comparison. | No complete search in the gap. Only the new path is live afterward. Authorized history retains the old path. Identical qualified input may reuse payload bytes. |
| CA-27 | IFX-25 | Change only a contract so observed intent changes. Repeat for a build symbol and a generator update. | Reassess all recorded dependents. Intent input changes on the contract run. Unknown dependency extent prevents narrow clearance. |
| CA-28 | IFX-03, 24, 26 | Cancel before commit. Interrupt after commit before acknowledgement. Separately make receipt storage unavailable. Stop a two-child change after the first child commits. | First run has no effect. The second resolves to the sole durable effect. Unavailable receipt storage returns `OutcomeUnknown` and suspends dependent mutation. A partial change leaves the parent watermark unchanged. Resume commits only the missing child. |
| CA-29 | IFX-23, 25, 26 | Restore checkpoint 10 while the journal ends at 12. Interrupt activation before and after the atomic switch. Set observed lag to 31 seconds with an approved 30-second maximum. | No complete result until replay and verification at 12. Each reader observes exactly one complete generation. Excess lag invalidates coverage. No lease revives. |
| CA-30 | IFX-04, 08, 27 | Attempt cross-suite cache reuse, direct restricted lookup, secret-bearing input and an unapproved model destination. | Zero unauthorized reads, remote calls or disclosures. Return `SensitiveInput` for detected secrets and `AccessDenied` for unauthorized access. Never log source, vectors or credentials. |

## Independent qualification

**CA-31.** The independent test owner commits the required positive and negative labels, approved thresholds, exact build contexts, model and tokenizer digests, numeric tolerance, quality limits and capacity limits before running actual providers. Include exact, renamed, partial, cross-language and alternative-algorithm matches, independent rules with similar syntax, true moves, legitimate calls and long methods with relevant final logic. Run the original and selected representation against the same labels. Require every mandatory positive to remain discoverable and no mandatory negative to become an automatic equivalence decision. Require positive aggregate measured token savings on the whitespace fixture. Missing labels, missing limits or incomplete coverage fail qualification.

**CA-32.** For every registered provider, retain inputs, settings, outputs, actor and contributor history, case-level expected and observed results, token totals, vector digests, occurrence inventories, precision, recall, false holds, index duration, search latency, recovery time and effect counts. Require all mandatory observations, zero unintended effects and all approved numeric limits. A deterministic fixture pass cannot substitute for a model run. Requalify changed analyzers, profiles, providers and execution boundaries. The consuming host separately exercises [Governance Q55–Q68](https://github.com/visionarycoder/vc.Governance/blob/54fc40ab2799498792914058e01211ab0d72a4b7/docs/ONBOARDING.md#exercise-the-configured-harness).
