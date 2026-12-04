---
title: Filter Contract
doc_type: reference
status: active
last_updated: 2026-12-03
---
# Filter Contract

Filtering owns predicates and portable predicate trees. QuerySpec/database access
owns query shape, projection and pagination; EF integration owns database translation.

FilterSpec<T> snapshots captured values at construction and caches its predicate.
Build returns a typed specification. Use BuildNode for the raw node contract.
See [[../filterspec/README|FilterSpec and QuerySpec]] for versioned JSON and migration.
Groups snapshot supplied lists, including lists supplied through with expressions.

Portable nodes support comparisons, Boolean members/constants, groups, negation,
string Contains/StartsWith/EndsWith, Any/All/Contains and constant-list membership.
Empty AND is true; empty OR is false. `$` denotes a scalar collection element.
Nested lambda paths are relative to their own parameter. Cross-scope comparisons,
custom comparers/operators and lossy numeric member conversions are rejected.

Unsupported syntax, invalid paths and invalid values throw. Never discard a
condition. Translation reads captured fields/properties and literal arrays; it
does not compile arbitrary method calls. Captured values use invariant formatting.
DateTime, DateTimeOffset and TimeOnly values use round-trip formatting; TimeOnly
seconds and fractional ticks must survive membership translation and JSON storage.
POCO execution preserves CLR null semantics: guard dereferences explicitly.
EF collation/null/provider behavior requires separate integration verification.

Raw node JSON uses `$type` for condition, group, collection, constant, not and members.
Existing enum values and leaf field names stay unchanged. Applications must enforce
allowed fields, size/depth limits and authorization before accepting external ASTs.

See [application-stack-usage.md](./application-stack-usage.md) for layered
Client/Manager/Access usage guidance with QuerySpec and EF Core integration.
