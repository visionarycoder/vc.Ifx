---
title: Using FilterSpec and QuerySpec in an Application Stack
doc_type: guide
status: active
last_updated: 2027-01-01
---
# Using FilterSpec and QuerySpec in an Application Stack

Use [[../filterspec/README|FilterSpec and QuerySpec]] for the complete API and migration guide.

## Component responsibilities

| Component | Responsibility |
| --- | --- |
| Client | Submit contract fields and a bounded page request to a Manager. |
| Manager | Coordinate the business operation and pass portable criteria to Access. |
| Engine | Supply business predicates when the operation requires business rules. |
| Access | Enforce policy, map fields, apply data restrictions and execute the provider query. |

## Request contract

```csharp
public sealed record CustomerCriteria(bool Active, decimal Balance);
public sealed record CustomerSearch(FilterSpec<CustomerCriteria> Filter, OffsetPageRequest Page);

var request = new CustomerSearch(
    FilterSpec<CustomerCriteria>.Create()
        .IsTrue(x => x.Active)
        .Between(x => x.Balance, 10m, 100m)
        .Build(),
    new OffsetPageRequest(0, 25));
string payload = JsonSerializer.Serialize(request);
```

A receiving component deserializes the same request type. Reject missing fields,
malformed JSON and invalid offsets before execution. Always scope queries to the
current caller independently of the submitted predicate.

## Access handler

Define the response in the Access contract project.

```csharp
public sealed class CustomerSearchResponse(bool success, List<int>? ids, ErrorCollection? errors = null)
    : ComponentResponse<List<int>>(success, ids, errors);
```

Return that concrete response from the handler.

```csharp
var policy = FilterPolicy<CustomerCriteria>.Create()
    .Allow(x => x.Active, FilterOperation.Equals)
    .Allow(x => x.Balance, FilterOperation.GreaterOrEqual, FilterOperation.LessOrEqual)
    .MaxPageSize(100)
    .Build();

var check = policy.Validate(request.Filter, request.Page.Size);
if (!check.Success)
    return new CustomerSearchResponse(false, null, check.ErrorsCollection);

var map = FilterMap<CustomerCriteria, CustomerRow>.Create()
    .Map(x => x.Active, row => row.Status == "A")
    .Map(x => x.Balance, row => row.Outstanding)
    .Build();

var ids = await QuerySpec<CustomerRow>.For(db.Customers.Where(x => x.TenantId == tenantId))
    .Where(request.Filter, map, policy)
    .OrderBy(x => x.Id)
    .Page(request.Page)
    .Select(x => x.Id)
    .ToListAsync(cancellationToken);
return new CustomerSearchResponse(true, ids);
```

Reuse a built policy or mapping while its configuration remains valid. Keep
bound queries within the context lifetime. Only portable criteria and results
cross component boundaries. The Access handler owns provider functions, ordering,
projection, tracking and transaction scope.

## Verification

Use the [framework test wrapper](../../tests/README.md) with source scopes `Filtering` and `Querying` in separate runs. Run the full solution to include provider integration tests.
