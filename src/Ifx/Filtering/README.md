---
title: "vc.Ifx.Filtering"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Filtering

Compose reusable predicates with `FilterSpec<T>`. [Querying](../Querying/README.md) owns ordering, paging and projection. [EF Core](../Querying/EntityFrameworkCore/Filtering/README.md) owns provider-specific translation. Use `vc.Ifx.Filtering.FilterNode` for the portable filter tree and `vc.Ifx.Querying.Serialization.SerializedFilterNode` for the separate query-filter format.

## Predicate Specifications

```csharp
var activeAdults = new FilterSpec<Customer>(customer => customer.IsActive)
    .Where(customer => customer.Age >= 18);
IQueryable<Customer> matching = activeAdults.Apply(customers);
FilterNode snapshot = activeAdults.ToFilterNode();
```

Where, And, Or and Not return new specifications. The portable tree
is the immutable snapshot. The expression and compiled delegate are cached per filter.
Use `FilterSpec<T>.Create()` or `Filter.For<T>()` for fluent composition.
`Build()` returns a typed specification and `BuildNode()` returns a raw portable node.
See [[../../../docs/filterspec/README|FilterSpec and QuerySpec]] for nested examples.

## Portable Execution

FilterExpression.Create<T>(node) produces a LINQ predicate without executing a
query. PocoFilterExecutionStrategy accepts both IEnumerable and IQueryable.
Unsupported expressions, malformed values, unknown paths and unsupported node
types throw rather than silently dropping conditions.

Supported portable operations include comparisons, Boolean members/constants,
groups, general negation, string operations, nested Any/All, collection Contains
and captured-list membership. Empty AND matches all; empty OR and empty IN match
none. Null comparisons are preserved. Null dereferences follow CLR behavior and
need explicit guards. Nullable comparisons and floating-point negation retain
their original Boolean semantics.

Groups hold read-only snapshots. Typed JSON uses version 1 and named operators.
Legacy FilterNode JSON remains readable. Captures are frozen at construction.
TimeOnly membership values preserve seconds and fractional ticks during portable
and JSON round trips.
See [the contract](../../../docs/filtering/filter-contract.md) for supported syntax,
scalar collection paths, serialization, compatibility and application validation.
See [the application-stack usage guide](../../../docs/filtering/application-stack-usage.md)
for layered Client/Manager/Access usage with QuerySpec and EF Core.
