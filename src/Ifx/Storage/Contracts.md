---
title: "Storage contracts"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# Storage contracts

## File and object contracts

`vc.Ifx.Storage.IStorageProvider` exposes asynchronous file and directory operations.
Await reads, writes, existence checks, enumeration and deletion. Pass a cancellation token to remote calls.
The concrete local provider also offers synchronous filesystem operations.
Use `IObjectStorageProvider` for portable object storage.

`IObjectStorageProvider` is an independent, optional contract for object storage.
The Local, FTP and Azure Blobs providers now implement it alongside the file and directory
interface. Their READMEs and conformance suites describe implemented capabilities
and provider-specific limits. It requires these members:

| Member | Result and semantics |
| --- | --- |
| `Capabilities` | Supported `StorageCapabilities` flags; no guarantee of authorization or availability. |
| `OpenReadAsync(StorageObjectRequest, CancellationToken)` | `Task<Stream>`; caller disposes the returned stream. Missing objects throw `FileNotFoundException`. |
| `WriteAsync(StorageWriteRequest, CancellationToken)` | `Task<StorageObjectMetadata>`; reads from the input's current position and leaves it open, including on failure. |
| `GetMetadataAsync(StorageObjectRequest, CancellationToken)` | `Task<StorageObjectMetadata?>`; null means absent. This also provides an existence check without another operation. |
| `DeleteAsync(StorageObjectRequest, CancellationToken)` | `Task`; succeeds when deleted or already absent, without an atomic existence result. |
| `ListAsync(StorageListRequest, CancellationToken)` | `IAsyncEnumerable<StorageObjectMetadata>`; unordered listing, empty for no matches, no directory entries, no snapshot guarantee. |

Every cancellation token defaults to `default`. There are no default interface
implementations and no DI registrations in this package.

## Requests and metadata

Paths are nonblank, opaque, provider-relative strings. Records preserve path case,
slashes, and whitespace within a nonblank path. Each provider validates its own
path restrictions and confinement; records do not call local filesystem APIs.

- `StorageObjectRequest(string path)` identifies an object.
- `StorageWriteRequest(string path, Stream content, bool overwrite = true)`
  requires a readable stream; it need not be seekable. The caller must keep the
  stream open and avoid concurrent use until the write finishes.
- `StorageListRequest(string prefix = "")` uses literal ordinal prefix matching.
  Empty selects all objects; null is invalid. Whitespace and wildcard characters
  are literal. Providers may use a broader native query and filter its results.
- `StorageObjectMetadata(string path, long? length = null,
  DateTimeOffset? lastModified = null, string? contentType = null,
  string? version = null)` represents immutable facts. Negative lengths are invalid;
  zero is valid. Null means unavailable. Version values remain opaque.

These sealed records have get-only properties and value equality. Stream equality
in write requests is reference equality, not content equality; copying a request
does not copy or transfer ownership of its stream. No request normalizes data or
performs I/O.

`StorageCapabilities` flags are `None=0`, `Read=1`, `Write=2`, `Delete=4`,
`Metadata=8`, `List=16`, and `CreateOnly=32`. `CreateOnly` supplements `Write`:
`overwrite: false` must either reject an existing object atomically or throw
`NotSupportedException`. A check-then-write sequence does not satisfy this promise.

## Failures and cancellation

New object providers reject null requests with `ArgumentNullException` and invalid
provider paths with `ArgumentException`. Record constructors reject null required
values, blank object paths, unreadable input streams, and negative content lengths.
Unsupported operations throw `NotSupportedException`; authorization failures throw
`UnauthorizedAccessException`. Other storage failures throw `IOException`, retaining
the underlying provider exception as `InnerException` when present. A create-only
conflict is an `IOException`. Errors must never be converted into absence or an
empty listing.

Providers honor cancellation before I/O, during pending I/O, and throughout async
enumeration, throwing `OperationCanceledException` with the supplied token. The
opening token covers opening a read stream; subsequent reads take their own tokens.
Failure or cancellation during a write does not promise rollback. Error mapping and
cancellation of later stream reads are responsibilities of the concrete provider's
returned stream and must be documented there.

These are requirements of the object contract, not a change to the behavior of
legacy filesystem overloads. Each provider owns its retry policy.

## Registration and provider selection

[StorageFactoryOptions](StorageFactoryOptions.cs) holds named implementations and their options. Register an implementation with `RegisterImplementation` and validate the configuration with `Validate()`. Use [StorageRegistrationBuilder](StorageRegistrationBuilder.cs) to compose named services. Queue and table registrations have dedicated contracts.

See the [provider matrix](README.md) for the service types and registration methods.
