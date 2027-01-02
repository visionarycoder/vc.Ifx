---
title: "Component and value contracts"
doc_type: readme
status: active
last_updated: 2027-01-01
---

# Component and value contracts

The `Ifx` assembly uses `vc.Ifx` as its root namespace. Import the capability that owns each type.

Use these technical contracts to build a component's own public contract.
The component owns its business operations, payloads and invariants. For
example, Ifx supplies the generic `ComponentResponse<T>` envelope and the
component defines the business meaning of `T` and the outcome of its operation.
See [[../../docs/architecture/root-library-consolidation#Infrastructure scope|infrastructure scope]].

## Component operations

Use [ComponentResponse](Component/ComponentResponse.cs) and [ComponentResponse<T>](Component/ComponentResponseOfT.cs) for outcomes that distinguish business errors from operational faults. `Success` states whether the required result was achieved. A successful save can include a fault from a secondary operation. A fault that prevents the save can accompany failure. Omitted collections resolve to their empty values. The generic response adds `Value`.

Define concrete requests and responses in the provider's contract project. Put operation fields on those types as properties. Derive from `ComponentRequest` and `ComponentResponse` for a fixed set of named properties. For a single typed value, derive a concrete response from the abstract `ComponentResponse<T>` and pass the value and outcome to its protected constructor. This changes direct construction of the former sealed generic type. Callers must construct the provider's concrete response instead.

| Type | Contract |
| --- | --- |
| `vc.Ifx.Component.ComponentRequest` and `ComponentRequest<T>` | Inheritable requests constructed with an `ILogger<ComponentRequest>`. The type argument is a marker. |
| `vc.Ifx.Component.ComponentBase<T>` | Provides a logger and a disposal lifecycle. |
| `vc.Ifx.Errors.ErrorCollection` and `FaultCollection` | Supply `ErrorsCollection` and `FaultsCollection` on a response. |
| `vc.Ifx.Component.ComponentResult` and `ComponentResult<T>` | Represent a success or a failure with a message and optional exception. Check `IsSuccess` before consuming `Value`. |
| [`vc.Ifx.Temporal.IClock`](Temporal/IClock.cs) | Exposes `UtcNow` for code that needs a replaceable clock. |

[ComponentResult<T>](Component/ComponentResultOfT.cs) supports `Match`, `Map` and `MapAsync`. Mapping preserves failures without invoking the mapper. Successful nullable results can contain null. Keep exception details inside the application boundary.

## Typed values

- [Identity<T>](Identification/Identity.cs) rejects empty GUIDs. `New()` creates a version 7 GUID and `NewRandom()` creates a version 4 GUID. Register `IdentityJsonConverterFactory` when the wire format requires a scalar GUID.
- [EntityIdentifier<TEntity,TKey>](Identification/EntityIdentifier.cs) preserves raw persistence keys. Use `Create` for validated application input.
- [NonEmptyText](Text/NonEmptyText.cs) preserves whitespace. [NonEmptyText<T>](Text/NonEmptyTextOfT.cs) trims it. Both reject blank input.
- [Month](Temporal/Month.cs) carries a name, abbreviation and ordinal. [Months](Temporal/Months.cs) holds the twelve calendar months in `All` and provides ordinal and name lookup. `Months.January` and `Months.Jan` refer to the same instance. `Ordinal` runs from 1 to 12, `Index` runs from 0 to 11 and `Months.Unknown` has ordinal 0.
- [Money](Finance/Money.cs) belongs to `vc.Ifx.Finance`. Numeric constraints live in `vc.Ifx.Numerics`.

Use [pipeline requests](Pipeline/IRequest.cs) for typed dispatch. The [interceptor contract](IInterceptor.cs) accepts both typed and proxy continuations.
