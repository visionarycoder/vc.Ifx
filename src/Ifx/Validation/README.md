---
title: "vc.Ifx.Validation"
doc_type: readme
status: active
last_updated: 2026-12-04
---

# vc.Ifx.Validation

The `vc.Ifx.Validation` namespace provides domain-neutral validation contracts,
ordered composition, and immutable structured results in the existing `Ifx` package.

- `IValidator<T>` evaluates a value.
- `ValidationFailure` carries stable rule codes, messages, and optional member paths.
- `ValidationResult` snapshots failures and exposes an immutable view.
- `ValidationPipeline<T>` runs validators in registration order and collects all failures.
- `IAsyncValidator<T>` permits asynchronous evaluators.
- `RulesEngine/JsonRuleSpecification<T>` loads versioned JSON rules and composes a persisted scope with FilterSpec/QuerySpec.

Application engines own domain-specific validators, including financial accounting
invariants. Access-dependent checks require the consuming application's approved
Engine-to-Access path; this library does not perform I/O or enforce transaction
isolation. Rule engines can be adapted to `IValidator<T>` without making an
expression evaluator a dependency of core validation.

This capability does not modify Governance LSI gates or replace the existing
source- and test-revision-pinned CI evidence pipeline.

Tests: `tests/unit/Ifx.UnitTests/Validation/ValidationTests.cs`.

Use [JSON rules](RulesEngine/README.md) for versioned business rules evaluated through `IAsyncValidator<T>`.
