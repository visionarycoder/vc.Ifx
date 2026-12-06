---
title: "vc.Ifx.Querying"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Querying

Describe database query shape while retaining the caller's query provider.
Filtering owns predicates; Querying adds immutable ordering, pagination and
projection for database access code.

Pass a deserialized `FilterSpec<T>` to `Where`, `And`, `Or` or `Not`.
The EF extension `WhereLike` accepts an explicit SQL pattern. See
[[../../../docs/filterspec/README|FilterSpec and QuerySpec]] for wire and provider semantics.

```csharp
var specification = new QuerySpec<Customer>()
    .Where(customer => customer.IsActive)
    .OrderBy(customer => customer.Name)
    .ThenBy(customer => customer.Id)
    .Page(offset: 0, size: 50)
    .Select(customer => new CustomerSummary(customer.Id, customer.Name));
var rows = await specification.Apply(db.Customers).ToListAsync(cancellationToken);
```

Every fluent operation returns a new specification. Use an explicit sort with
`Page` and supply a unique tie-breaker. A positive `SkipItems` offset also requires
a sort or `UseKey` when the query is built. `TakeItems` by itself limits the result.
Apply never enumerates the query. Database access code owns cancellation, context
lifetime, transactions, tracking and provider-specific includes.

Use FilterMap for contract-to-entity expressions and FilterPolicy for allowed
paths, operators and limits. QuerySpec accepts local EF expressions directly.
A bound query reuses its plan and never caches rows. Cursor tokens include order
metadata and full precision values. In-memory cursors follow LINQ ordering for
floating-point values, including ties on NaN. Relational queries use values
supported by the database provider. Restart pagination after upgrading.

Legacy QueryFilter and existing extensions remain available. The version-1 structural
JSON format has a real embedded schema, working polymorphic serialization without
runtime type discriminators, strict validation and operator rehydration through
core Filtering. Invalid input never becomes an unrestricted query. Case-insensitive
compatibility filters use CLR semantics; database provider support varies.

See [the contract](../../../docs/filtering/query-contract.md) for versioning and
validation. Tests include SQLite queries, malformed payloads, schema/operator
consistency, null semantics and serialization roundtrips.
See [the application-stack usage guide](../../../docs/filtering/application-stack-usage.md)
for layered Client/Manager/Access usage with FilterSpec and EF Core.

## Paging and serialization

Use `OffsetPageRequest` for a zero-based offset and positive size. `vc.Ifx.Pagination.PageRequest` represents page numbers. Use `CursorRequest` for continuation-based paging. [SerializedFilterNode](Serialization/SerializedFilterNode.cs) belongs to the query-filter serializer. [FilterNode](../Filtering/FilterNode.cs) belongs to the portable filter tree.
