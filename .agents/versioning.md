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

`VersionPrefix` in [[../Directory.Build.props]] defines the package and runtime release version. Keep package metadata, [[../src/Ifx/GlobalConstants.cs]], tests, and current documentation aligned with that value. `AssemblyVersion` preserves the existing binary identity during the pre-release version reset. Consumers continue to use their adopted package versions or commit pins until their baseline is updated through framework adoption.

Use the version format `MAJOR.MINOR.PATCH`:

| Change | Increment | Example |
| --- | --- | --- |
| Backwards-compatible bug fix | PATCH | `1.0.0` → `1.0.1` |
| Backwards-compatible capability | MINOR | `1.0.0` → `1.1.0` |
| Backwards-incompatible change | MAJOR | `1.0.0` → `2.0.0` |

Reset lower-order components to zero when incrementing a higher-order component. The first stable release is `1.0.0`.
