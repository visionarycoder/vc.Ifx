---
title: Release Checklist
doc_type: runbook
status: active
last_updated: 2026-12-05
---

# Release Checklist

Use this checklist with the [branching playbook](branching-strategy.md) and
[quality workflow guide](../../.infra/yaml/README.md). Publication is an explicit
release operation; documentation updates do not authorize tagging or publishing.

## Before Tagging

- [ ] Review and merge the changes intended for this release.
- [ ] Set the intended package version in repository configuration; verify every
  package's evaluated PackageVersion matches the planned stable vX.Y.Z tag.
- [ ] Obtain a passing quality run for the intended commit, including full coverage,
  reports, tested-binary package validation, and exact archive manifest checks.
- [ ] Verify the ASP.NET Core, Windows MAUI, and Android MAUI
  [runtime package consumers](../packaging/README.md#runtime-package-consumers)
  and record any separately required device or IDE checks.
- [ ] Confirm required checks and GitHub Packages permissions. Verify the NuGet.org
  Trusted Publishing policy for `visionarycoder/vc.Ifx` and `publish.yml` allows
  new packages and versions matching `vc.*`.
- [ ] Update affected package documentation, architecture decisions, and release
  notes. Update best practices or the dated radar only when a review warrants it.
- [ ] Obtain release approval and record the exact commit and version.

## Tag And Publish

- [ ] Create and push an annotated stable vX.Y.Z tag on the approved main revision.
- [ ] Verify the tag's quality job passes, including exact package-version matching.
- [ ] Verify the GitHub Packages and NuGet.org jobs consume the same validated
  archives and confirm the package contents that each feed serves. NuGet.org
  uses Trusted Publishing and receives the symbol archives.
- [ ] Retain build, coverage, report, and package verification evidence.

A push to main retains validated packages as workflow artifacts. The annotated
release tag triggers publication to both feeds. Reusing a version succeeds only
when the downloaded package contents match the staged archive.

## After Publication

- [ ] Publish the GitHub Release with reviewed release notes.
- [ ] Review and merge the changelog PR opened by the release-published workflow.
- [ ] Record actual hosted/IDE acceptance and any remaining limitations in the plan;
  do not mark external checks complete from local evidence alone.
