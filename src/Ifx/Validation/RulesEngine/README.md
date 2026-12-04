---
title: "vc.Ifx.Validation.RulesEngine"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Validation.RulesEngine

Import `vc.Ifx.Validation.RulesEngine` for [JsonRuleSpecification<T>](JsonRuleSpecification.cs). The [validation contracts](../README.md) live one namespace above it.

`JsonRuleSpecification<T>` loads a versioned JSON document and implements
`IAsyncValidator<T>`. Rule expressions remain in JSON; no runtime rule mutation or
application-specific code is embedded in the shared Ifx implementation.

Document properties:

- `schemaVersion`: currently 1.
- `workflowName`: name of the workflow to run.
- `scope`: optional persisted `vc.Ifx.Filtering.FilterNode` JSON (uses `$type`).
- `workflows`: Microsoft RulesEngine workflow objects containing `Rules`.

`Scope` is a `FilterSpec<T>`; `ApplyTo(QuerySpec<T>)` composes the same
persisted scope into database queries without materializing them. Scope selection
and rule evaluation are different operations: RulesEngine expressions are executed
in memory, **not translated to SQL**. A value outside scope passes without running
rules. All rule failures are returned as `ValidationFailure` with stable rule codes.

Usage:

```csharp
string json = /* JSON supplied from a trusted configuration store */;
var rules = JsonRuleSpecification<Transaction>.FromJson(json);
var scopedQuery = rules.ApplyTo(new QuerySpec<Transaction>());
var selected = scopedQuery.Apply(queryableTransactions); // provider composes scope
foreach (var transaction in selected)
{
    ValidationResult result = await rules.ValidateAsync(transaction);
}
```

The executable math, date, logic, and string example is persisted in
`tests/unit/Ifx.UnitTests/Validation/foundational-rules.json`.

RulesEngine uses dynamic C# expression evaluation. **Only load trusted, reviewed
JSON definitions**; do not accept untrusted rule expressions from users or network
inputs. This adapter rejects action blocks, local parameters, and nested rule
graphs, but it is not a sandbox for untrusted expressions. The JSON store, version
control, integrity checks, and authorization to update rules belong to consumers.
