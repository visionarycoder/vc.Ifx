---
title: "vc.Ifx.Storage"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Storage

Choose the contract by the operation. The [storage contracts](Contracts.md) describe stream ownership, cancellation, metadata and provider capabilities. Register logging before resolving providers that take a logger.

| Provider | Registration | Contract |
| --- | --- | --- |
| [Local](Local/README.md) | `AddLocalStorage` or `AddNamedLocalStorage` | `IStorageProvider` |
| [FTP](Ftp/README.md) | `AddFtpStorage` or `AddNamedFtpStorage` | `IStorageProvider` |
| [Azure Blob](Blob/README.md) | `AddAzureBlobStorage` or `AddNamedAzureBlobStorage` | `IStorageProvider` |
| [S3](S3/S3StorageExtensions.cs) | `AddS3ObjectStorage` or `AddNamedS3ObjectStorage` | `IObjectStorageProvider` |
| [Azure Table](Table/README.md) | `AddAzureTableStorage` or `AddNamedAzureTableStorage` | `ITableStorageProvider` |

Use the provider-specific namespace for registration. Local registration is in `vc.Ifx.Storage`. Local, FTP and Blob also implement `IObjectStorageProvider`. Resolve the registered file provider and check its object capabilities when using portable operations.

```csharp
using vc.Ifx.Storage;
using vc.Ifx.Storage.Local;

services.AddNamedLocalStorage("reports", new LocalStorageOptions { RootPath = reportsDirectory });
```

Resolve the keyed provider with `GetRequiredKeyedService<IStorageProvider>("reports")`. The configured root applies to local object operations. File methods take native filesystem paths.

## SQLite revision journal

Use `vc.Ifx.Storage.Sqlite.SqliteRevisionStore` with an open SQLite connection
owned by the caller. Initialize once per database. Use one connection per
concurrent writer. Commit with revision zero for creation or the last observed
revision for replacement. A request ID is unique across the journal. Retrying
an identical write returns the original receipt. Reconcile a stale revision
before issuing a new request. Retain history for the lifetime of the journal.

One publisher drains NextPublication in order. Apply each receipt to an
idempotent destination that rejects stale revisions. ConfirmPublication only
after durable delivery. A restart may redeliver an unconfirmed receipt.
Content hashes detect inconsistent bytes. The host owns authorization,
independent evidence, backup and recovery.

### Portable publication and recovery

Use `ReadHistory(address)` to read validated, ordered revisions of an individual stream. Use the original request ID and expected prior revision when reconstructing a local projection in a new, isolated database. Never import over a divergent live journal.

For publications to a versioned destination, prefer `ConfirmPublication(requestId, destinationRevision, contentSha256)` after the protected host independently verifies the committed bytes at that destination revision. The confirmation and destination reference commit atomically. Identical retries return without changing the evidence; conflicting destination revisions, mismatched digests and out-of-order confirmations fail. `ReadPublicationRevision(requestId)` returns the stored reference or null when no evidence exists, including publications confirmed with the original one-argument API. A legacy confirmation may be supplemented only after independent verification. Call `Initialize()` before using the new API, including on an existing database.

The journal is not a Git merge format, an authorization mechanism or a distributed transaction coordinator. Keep it on the runtime host. The consuming application owns event encoding, authentication, authority fencing, publication to protected repositories, artifact verification and recovery reconciliation. A Git revision reference recorded by this API is caller-supplied evidence, not independently authenticated by Ifx.


### Local ownership fencing

A protected host can establish a host-local generation using
`AdvanceFence(address, expectedGeneration)`. Only the current expected
generation can advance, and the compare-and-swap runs in SQLite. Fence updates
stay outside the publication queue. Use `CommitIfCurrent` for an authorized
mutation. The generation check, idempotent receipt, revision comparison, and
publication enqueue share one transaction. A stale generation cannot commit or
claim a successful retry. A protected reader can reconcile using `Receipt`.

The host must authorize a handoff, obtain exclusive runtime ownership, and
authenticate the caller before doing any of these operations. A new host must
reconcile its state and pending effects before starting a fresh generation.
`Commit` is available for unfenced streams and must stay outside the worker
boundary. The SQLite fence applies to this database, not to network calls or
a restored copy of the database.

### Suite runtime integration

Use the [vc.Agentic delivery adapter](https://github.com/visionarycoder/vc.Agentic/tree/390f2f8ed4734315ec02913a8666ea8e5c01870f/samples/delivery)
from the suite's adopted revision inside the protected Scribe host. Build it
against the Ifx and Governance assemblies selected by the same framework lock.
Keep one local delivery journal per suite across all worktrees. Only the host
opens it. Other processes submit authenticated requests through the host.

| Event | Host action |
| --- | --- |
| Installation or interrupted setup | Repeat `init` with the same suite and launch identity. Verify both intake receipts before activation. |
| Authorized ownership handoff | Reconcile pending effects, then call `activate` with the observed generation. A lost response requires reconciliation before another advance. |
| Work transition | Submit `advance` with the original request, independently observed controls and frozen evidence. Check the recorded revision on an uncertain result. |
| Publication | Read `next`, deliver idempotently and verify the destination bytes independently before `confirm-at`. Compare `publication-revision` on retry. |

[Messaging providers](../Messaging/README.md) can notify consumers of committed
work. A transport acknowledgement alone cannot confirm publication. Keep the
journal authoritative and deduplicate repeated notifications by request ID.
