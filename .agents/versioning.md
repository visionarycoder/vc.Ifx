---
title: vc.Ifx Versioning
doc_type: policy
status: active
last_updated: 2026-12-08
tags:
  - release
  - semantic-versioning
related_docs:
  - README.md
  - ../Directory.Build.props
---

# vc.Ifx Versioning

`VersionPrefix` in [[../Directory.Build.props]] defines the public package and runtime version. The shared build derives `AssemblyVersion` as `MAJOR.MINOR.PATCH.0`. Keep [[../src/Ifx/GlobalConstants.cs]], tests, and current documentation aligned with the public version. Consumers use their adopted versions and rebuild when moving from the previous assembly identity to the development assembly identity.

Use the version format `MAJOR.MINOR.PATCH`:

| Change | Increment | Example |
| --- | --- | --- |
| Backwards-compatible bug fix | PATCH | `1.0.0` → `1.0.1` |
| Backwards-compatible capability | MINOR | `1.0.0` → `1.1.0` |
| Backwards-incompatible change | MAJOR | `1.0.0` → `2.0.0` |

Reset lower-order components to zero when incrementing a higher-order component. The first stable release is `1.0.0`.

The 0.7.0 development release has one approved exception to the major version rule. The generic component response now requires a provider-defined subclass. See the [migration note](../README.md) before upgrading.
