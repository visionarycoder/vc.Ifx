---
title: FilterSpec and QuerySpec
doc_type: guide
status: active
last_updated: 2026-12-04
---

# FilterSpec and QuerySpec

vc.Ifx.Filtering owns predicates and the portable FilterNode contract.
vc.Ifx.Querying owns local query composition. Ifx includes the
vc.Ifx.Querying.EntityFrameworkCore.Specifications execution extensions.

## Portable predicates

Use `FilterSpec<T>` in a request DTO. System.Text.Json writes version 1 with
named operators and typed scalar values. For example, a Boolean and an integer
membership list travel as ordinary JSON.

```json
{"version":1,"operator":"And","conditions":[{"property":"IsOpen","operator":"Equal","value":true},{"property":"Id","operator":"In","values":[2,5]}]}
```

Ifx 5.0 reads and writes the versioned FilterSpec format. Convert any persisted
`$type` filter payloads using a 4.x reader before upgrading.

```csharp
using vc.Ifx.Filtering;
using System.Text.Json;

var eligible = FilterSpec<Order>.Create()
    .GreaterThanOrEqual(order => order.Total, 100m)
    .Or(order => order.IsPriority)
    .Build();
var filter = FilterSpec<Order>.Create()
    .Equal(order => order.IsOpen, true)
    .And(eligible)
    .Not(order => order.IsCancelled)
    .Build();
string json = JsonSerializer.Serialize(filter);

// In the receiving component:
var received = JsonSerializer.Deserialize<FilterSpec<Order>>(json)!;
```

Builder calls accumulate left to right. The example means
`IsOpen AND (Total >= 100 OR IsPriority) AND NOT IsCancelled`.
Each comparison adds an AND clause. Use `Or(spec)` or `Or(predicate)` for alternatives.
`Not()` negates the entire accumulated filter. An empty builder matches all rows.
`Build()` replaces `BuildSpec()` and returns a validated `FilterSpec<T>`.
Change calls that expect a raw node from `Build()` to `BuildNode()`.
Both preserve earlier snapshots when the builder changes.

| Intent | Builder calls |
| --- | --- |
| Compare | Equal, NotEqual, GreaterThan, GreaterThanOrEqual, LessThan, LessThanOrEqual |
| Match literal text | Contains, StartsWith, EndsWith |
| Check membership | In, NotIn |
| Check a range | Between, NotBetween, OnDate |
| Check presence | IsNull, IsNotNull, IsEmpty, IsNotEmpty, IsNullOrWhiteSpace |
| Compare members | CompareMembers or `Where(x => x.Start < x.End)` |
| Check a flag | IsTrue, IsFalse |
| Combine | Where, And, Or, Not, AndNot, OrNot, WhereIf, AndIf, OrIf |
| Query collections | Any, All, None, HasElements, `Where(x => x.Tags.Contains("priority"))` |

The builder snapshots values when adding each clause. A directly constructed
`new FilterSpec<T>(predicate)` freezes captured values immediately. Built-in
casts preserve CLR behavior, including truncation and checked overflow.
`Between` includes both bounds by default. `OnDate` uses local calendar boundaries
without a time zone conversion. Nested callbacks must add at least one predicate.
Unsupported local expressions fail during translation. Typed JSON rejects missing
constructor arguments, duplicate or unknown fields, null roots and invalid paths.
Use the same member names and compatible types on both sides, or explicitly map
contract fields in the accessor. The accessor owns permitted fields, operators,
query cost and mandatory data restrictions. Apply mandatory restrictions to the
base query before composing caller-controlled alternatives.

## Contract mapping and validation

```csharp
var policy = FilterPolicy<Order>.Create()
    .Allow(x => x.IsOpen, FilterOperation.Equals)
    .Allow(x => x.Total, FilterOperation.GreaterOrEqual)
    .Allow(x => x.IsPriority).Allow(x => x.IsCancelled)
    .MaxDepth(8).MaxConditions(30).MaxMembershipValues(100).MaxPageSize(50).Build();
var validation = policy.Validate(received, request.Size);
if (!validation.Success) return validation;

var mapping = FilterMap<Order, OrderRow>.Create()
    .Map(x => x.IsOpen, row => row.Status == "A")
    .Map(x => x.Total, row => row.Amount)
    .Map(x => x.IsPriority, row => row.Priority)
    .Map(x => x.IsCancelled, row => row.Cancelled)
    .Build();
var query = QuerySpec<OrderRow>.For(db.Orders.Where(row => row.TenantId == tenant))
    .Where(received, mapping, policy);
```

Policies deny unlisted paths. Allow the collection and its element paths separately,
for example `Lines` and `Lines.Quantity` or `Tags.$` for scalar elements.
The default limits are depth 16, 100 conditions, 1,000 values per membership and
500 rows per requested page. A policy supplied to Where also checks later page sizes. Bound incoming message size before deserialization.
Policy failures return component errors. Unmapped members throw before execution.
Mappings substitute scalar or compatible collection expressions directly into LINQ.

## Provider queries

QuerySpec is immutable. Each fluent call returns a new shape; retain its result.
A source-independent shape uses Apply(source). A shape bound with For(source)
supports ToQueryable and provider execution extensions.

```csharp
using vc.Ifx.Filtering;
using vc.Ifx.Querying;
using vc.Ifx.Querying.EntityFrameworkCore.Specifications;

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

Use `WithIncludes(q => q.Include(x => x.Lines).ThenInclude(x => x.Product))`
for an EF navigation chain. `AsSplitQuery()`, `TagWith()`, `AsTracking()`,
`AsNoTracking()` and `Distinct()` configure provider execution. The Access component
can supply provider functions directly, such as a deployment-specific
`EF.Functions.Collate` comparison. Keep provider expressions out of FilterSpec.

ToListAsync applies includes and defaults to no tracking, including projections
that retain entities. Use AsTracking to opt into tracking. FirstOrDefaultAsync
and SingleOrDefaultAsync honor the same settings. SumAsync, AverageAsync,
MinAsync and MaxAsync aggregate the composed page. ToPagedResultAsync executes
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
paging cannot be combined. Use non-null keys and direct member paths. Tokens
contain the sort paths, directions, types and values. Discard pre-upgrade cursors.
For strings, seek ties follow the in-memory sort comparison or provider collation.
Keep the same filter and collation or culture between pages. Tokens are readable and
carry no authority. AfterCursor affects Apply, ToQueryable and materializers.
CountAsync and AnyAsync respect the seek position and ignore offset and limit.
Use `Page(new OffsetPageRequest(offset, size))` or `ToCursorPageAsync(new CursorRequest(size, token), ct)`.
Only request a subsequent page when NextCursor has a value.

## Ownership

FilterGroupBuilder resides in vc.Ifx.Filtering. SortClause, SortDirection, PagedResult
and CursorPage reside in vc.Ifx.Querying. One internal QueryPlan implements provider
composition, sorting and pagination; it is not a public compatibility facade.
Database access code owns context lifetime, transactions and cancellation.
