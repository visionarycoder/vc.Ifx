---
title: FilterSpec and QuerySpec
doc_type: guide
status: active
last_updated: 2026-12-03
---

# FilterSpec and QuerySpec

vc.Ifx.Filtering owns predicates and the portable FilterNode contract.
vc.Ifx.Querying owns local query composition. Ifx includes the
vc.Ifx.Querying.EntityFrameworkCore execution extensions.

## Portable predicates

Use `FilterSpec<T>` in a request DTO. System.Text.Json writes the existing
`FilterNode` JSON shape with its `$type` discriminator and numeric operators.
Only member paths, operators, groups and values cross the boundary.

```csharp
using vc.Ifx.Filtering;
using System.Text.Json;

var eligible = Filter.For<Order>()
    .GreaterThanOrEqual(order => order.Total, 100m)
    .Or(order => order.IsPriority)
    .BuildSpec();
var filter = Filter.For<Order>()
    .Equal(order => order.IsOpen, true)
    .And(eligible)
    .Not(order => order.IsCancelled)
    .BuildSpec();
string json = JsonSerializer.Serialize(filter);

// In the receiving component:
var received = JsonSerializer.Deserialize<FilterSpec<Order>>(json)!;
```

Builder calls accumulate left to right. The example means
`IsOpen AND (Total >= 100 OR IsPriority) AND NOT IsCancelled`.
Each comparison adds an AND clause. Use `Or(spec)` or `Or(predicate)` for alternatives.
`Not()` negates the entire accumulated filter. An empty builder matches all rows.
`Build()` still returns a node. `BuildSpec()` validates the snapshot against T.
Both preserve earlier snapshots when the builder changes.

| Intent | Builder calls |
| --- | --- |
| Compare | Equal, NotEqual, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual |
| Match literal text | Contains, StartsWith, EndsWith |
| Check membership | In |
| Combine | Where, And, Or, Not |
| Query collections | `Where(x => x.Lines.Any(line => line.Quantity > 0))`, All, Contains |

The builder snapshots values when adding each clause. A directly constructed
`new FilterSpec<T>(predicate)` captures values at serialization or `ToFilterNode()`.
Unsupported local expressions fail during translation. Typed JSON rejects missing
constructor arguments, duplicate or unknown fields, null roots and invalid paths.
Use the same member names and compatible types on both sides, or explicitly map
contract fields in the accessor. The accessor owns permitted fields, operators,
query cost and mandatory data restrictions. Apply mandatory restrictions to the
base query before composing caller-controlled alternatives.

## Provider queries

QuerySpec is immutable. Each fluent call returns a new shape; retain its result.
A source-independent shape uses Apply(source). A shape bound with For(source)
supports ToQueryable and provider execution extensions.

```csharp
using vc.Ifx.Filtering;
using vc.Ifx.Querying;
using vc.Ifx.Querying.EntityFrameworkCore;

var specification = QuerySpec<Order>.For(db.Orders)
    .Where(received)
    .Or(group => group.Where(order => order.IsPriority)
                      .And(order => order.Total > 10m))
    .Not(order => order.IsCancelled)
    .OrderByDescending(order => order.CreatedUtc)
    .ThenBy(order => order.Id)
    .Include(order => order.Customer)
    .Page(offset: 0, size: 25);
PagedResult<Order> result = await specification.ToPagedResultAsync(ct);
```

Page takes a zero-based item offset and positive size, and requires explicit
ordering. Page(offset: 25, size: 25) selects the second window of 25 items.
Supply a unique tie-breaker to make ordering deterministic. OrderBy replaces the
primary ordering; ThenBy adds a tie-breaker.

Grouped Where, And, Or and Not clauses preserve their parentheses. Straight
predicate composition is left-to-right. Not(predicate) appends AND NOT predicate;
FilterSpec.Not negates its entire predicate.

The provider translates the resulting LINQ expression to SQL where supported.
Portable values become captured parameters. Literal text helpers guard a null
string and preserve literal percent and underscore characters. Guard nullable
intermediate objects explicitly. For intentional SQL patterns use
`WhereLike(order => order.Reference, "INV-%")` in the accessor. An optional
single escape character quotes wildcard characters. Case sensitivity and index
use depend on the provider, collation, pattern and indexes. Inspect generated SQL
and the database execution plan for the deployed provider.

ToListAsync applies includes and no-tracking reads. ToPagedResultAsync executes
page and count queries sequentially on the context; the count ignores pagination
and honors filtering. These are two queries and do not promise a transactionally
consistent snapshot. CountAsync and AnyAsync also ignore pagination.

## Cursor paging

```csharp
var first = await QuerySpec<Order>.For(db.Orders)
    .OrderBy(order => order.CreatedUtc)
    .UseKey(order => order.Id)
    .ToCursorPageAsync(pageSize: 25, ct);

var next = await QuerySpec<Order>.For(db.Orders)
    .OrderBy(order => order.CreatedUtc)
    .UseKey(order => order.Id)
    .AfterCursor(first.NextCursor)
    .ToCursorPageAsync(pageSize: 25, ct);
```

UseKey supplies a stable identity key and final tie-breaker. Cursor and offset
paging cannot be combined. Tokens encode sort values; they are not encrypted or
an authorization boundary. Keep the filter and ordering consistent between pages.

## Ownership

FilterGroupBuilder resides in vc.Ifx.Filtering. SortClause, SortDirection, PagedResult
and CursorPage reside in vc.Ifx.Querying. One internal QueryPlan implements provider
composition, sorting and pagination; it is not a public compatibility facade.
Database access code owns context lifetime, transactions and cancellation.
