---
title: Branching Strategy Playbook
doc_type: guide
status: active
last_updated: 2026-12-05
---

# Branching Strategy Playbook

## Current Automation

This guide describes [publish.yml](../../.github/workflows/publish.yml), not an
unconfigured versioning proposal. There is no NBGV setup, nightly schedule, or
automatic alpha/preview/RC version derived from a branch name.

| Event | Quality gate | Publication after success |
| --- | --- | --- |
| Pull request | Complete quality job | None |
| Merge queue | Complete quality job | None |
| Manual dispatch | Complete quality job | None |
| Push to main | Complete quality job | GitHub Packages |
| Push of a matching stable vX.Y.Z tag | Complete quality job and version check | NuGet.org |
| Push to another branch | Instruction consistency | None |

The tag trigger is broader than the release policy: the quality job rejects tags
that are not stable `vX.Y.Z` or do not match every package's evaluated version.
A stable tag does not also publish to GitHub Packages; that step is main-only.

## Branch Policy

Use main for integration. Develop changes on short-lived branches and merge through
reviewed pull requests. Optional release branches can isolate stabilization, but
their names do not change versions or enable publication. Open a pull request or
use manual dispatch to run this quality workflow for another branch.

Use the [[../../.github/rulesets/protect-main.json|Protect main ruleset]] in
GitHub repository settings. The ruleset requires an up-to-date pull request
and four GitHub Actions checks for `main`. It also restricts deletion and
force pushes on that branch.

VBD validation reports a check for every pull request and merge queue candidate.
SQL Server conformance runs for changes that affect query behavior and reports a
skipped check for changes outside its scope. Enable **Automatically delete head
branches** under **Settings → General → Pull Requests** to remove merged topic
branches.

## Version And Release Preparation

1. Choose the intended package version and set it in repository configuration.
   Check every package's evaluated PackageVersion, including any overrides.
2. Complete review and quality verification for the intended release commit.
   Do not use historical build/coverage artifacts as proof for a new revision.
3. After release approval, create a matching stable tag on that commit and push it.
4. Verify the tag quality job, exact artifact manifest, and NuGet.org publication.

Tags never assign or rewrite versions. Both feeds use `--skip-duplicate`, so
reusing a version cannot overwrite an existing package. Choose a new version for
changed package contents.

Each publishing job rechecks the exact manifest of the archives validated in
the same workflow run. The main-branch job uses the repository token for GitHub
Packages. The stable-tag job uses Trusted Publishing to exchange its GitHub OIDC
token for a short-lived NuGet.org API key. See the [release checklist](release-checklist.md)
for the policy binding and release verification.

## Changelog

[update_changelog.yml](../../.github/workflows/update_changelog.yml) responds to a
GitHub Release being published and opens a changelog pull request. Pushing a Git tag
alone does not run that workflow. Review and merge the resulting PR after publishing
the Release; prepare release notes before tagging.

## Flow

```mermaid
flowchart LR
    Branch[Working branch] --> PR[Reviewed pull request]
    PR --> Quality[Quality gate]
    Quality --> Main[Merge to main]
    Main --> MainQuality[Push quality gate]
    MainQuality --> GitHub[GitHub Packages]
    Main --> Approval[Release approval and matching stable tag]
    Approval --> TagQuality[Tag quality gate]
    TagQuality --> NuGet[NuGet.org]
    NuGet --> Release[Publish GitHub Release]
    Release --> Changelog[Changelog pull request]
```

## Related Guides

- [Release checklist](release-checklist.md)
- [CI quality and publishing](../../.infra/yaml/README.md)
- [Quarterly review](quarterly-radar-review.md)
- [Architecture radar](quarterly-radar-review.md)
