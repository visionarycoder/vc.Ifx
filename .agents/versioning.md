---
title: vc.Ifx Versioning
doc_type: policy
status: active
last_updated: 2026-12-01
tags:
  - release
  - semantic-versioning
related_docs:
  - README.md
  - ../Directory.Build.props
---

# vc.Ifx Versioning

The repository version is defined by `VersionPrefix` in [[../Directory.Build.props]]. Keep package metadata, [[../src/ifx/GlobalConstants.cs]], tests, and current documentation aligned with that value.

Use the version format `MAJOR.MINOR.PATCH`:

| Change | Increment | Example |
| --- | --- | --- |
| Backwards-compatible bug fix | PATCH | `1.0.0` → `1.0.1` |
| Backwards-compatible capability | MINOR | `1.0.0` → `1.1.0` |
| Backwards-incompatible change | MAJOR | `1.0.0` → `2.0.0` |

Reset lower-order components to zero when incrementing a higher-order component. The first stable release is `1.0.0`.
