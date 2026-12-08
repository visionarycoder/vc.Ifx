---
title: Documentation Governance Instruction
description: Documentation governance and remediation workflow
doc_type: instruction
status: active
last_updated: 2026-12-07
target_audience: ai
complexity: low
estimated_tokens: 900
prerequisites: []
related_skills:
  - documentation-governance
  - documentation-link-repair
  - documentation-file-placement
  - documentation-style-collaboration
applyTo: '**/*.md'
tags:
  - instructions
  - documentation
---
# Documentation Governance Instruction

Agent applies this guidance when creating, reviewing, moving, or archiving documentation.

## Objectives

Agent organizes markdown assets by purpose and lifecycle.
Agent preserves link validity after file moves and renames.
Agent aligns front matter with repository standards.
Agent uses collaborative language without commanding tone.

## Markdown and diagrams

Author Obsidian-compatible Markdown. Use repository-relative Markdown links
for navigation that must work in GitHub and other Markdown readers. Use
Obsidian wiki links and aliases where the intended readers support them.
Resolve links and heading anchors from the document's location.

Refresh the edited document's YAML front matter as part of the same change.
Apply the repository's [Front Matter Standard](frontmatter-standard.instructions.md).

Include at least one Mermaid diagram of component boundaries and interactions
in every System Design. Use fenced `mermaid` flowcharts for all activity
diagrams. Show the relevant actions, branches and outcomes and verify that the
diagram renders.

## Canonical Locations

| Asset Type | Location | Purpose |
|---|---|---|
| Copilot instructions, prompts, skills | `.agents/**` | Agent-discoverable assets |
| Architecture decisions | `docs/adr/**` | ADR records |
| Developer how-to content | `docs/developer-guide/**` | Team guidance |
| Long-form plans, reports, guidance | `docs/instructions/**` | Extended documentation |
| Retired material | `docs/archive/**` | Historical reference |

## Workflow

| Step | Agent Action | Test | Pass Criteria |
|---|---|---|---|
| 1. Verify links | Agent checks local links and headings in changed Markdown files. | Resolve each target from the document. | Zero broken local links. |
| 2. Update front matter | Agent refreshes the date and any metadata affected by the edit. | Run `npm run frontmatter:validate`. | Metadata describes the edited document and validation passes. |
| 3. Verify placement | Agent compares file path to canonical location table. | Check file directory. | File resides in correct canonical location. |
| 4. Update dependents | Agent updates inbound links and indexes when file moves or renames. | Search for old path references. | Zero references to old path remain. |
| 5. Apply tone | Agent uses collaborative phrasing without command language. | Scan for imperative commands. | Documentation avoids commanding phrasing and directive forms. |

## Skill Orchestration

Shared documentation skills are maintained in vc.Agentic. Agent starts with `documentation-governance` and loads `documentation-link-repair`, `documentation-file-placement`, or `documentation-style-collaboration` as needed. Do not recreate these packages under `.agents/skills`.
