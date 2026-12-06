---
name: cdc-file-validation
title: CDC File Validation
description: Validate CDC ZIP packages against the adopted file-format contract and classify package, file, header, and row defects.
doc_type: skill
status: active
last_updated: 2026-12-05
target_audience: ai
complexity: medium
estimated_tokens: 1580
related_docs:
  - https://learn.microsoft.com/en-us/sql/relational-databases/track-changes/about-change-data-capture-sql-server
appliesTo: '**/*.{zip,csv,cs,md}'
tags:
  - cdc
  - validation
  - zip
  - csv
  - sql-server
---
# CDC File Validation

Validate the archive before import. Use the consuming suite's approved file-format contract for entry counts, naming patterns, control records, CDC metadata, and value types.

## Required inputs

| Input | Required | Use |
| --- | --- | --- |
| ZIP package | Yes | Read the archive bytes or file path. |
| Adopted file-format contract | Yes | Resolve package structure, required table files, naming rules, control record format, and field constraints. |
| Target schema | Yes | Resolve business columns from the destination schema or entity types. |
| Validation sink | No | Record defects in the configured log, queue, or failed-record store. |

## Workflow

| Step | Check | Pass condition |
| --- | --- | --- |
| 1 | Open the ZIP and enumerate its file entries. | The archive opens and every file entry is readable. |
| 2 | Validate the required control and data files against the contract. | The archive contains each required entry with the expected multiplicity. Every extra entry is allowed by the contract. |
| 3 | Check file names and any package timestamp across entries. | File names match the adopted patterns and timestamp values agree where required. |
| 4 | Parse the control records and match them to data files. | Each required table has the expected control entry and every record count is a nonnegative integer. |
| 5 | Count actual data rows. | Actual data-row counts match control counts and exclude file header rows. |
| 6 | Validate CDC metadata and business headers. | Required fields are present and CDC metadata appears in the order required by the contract. |
| 7 | Parse CDC and business values against their declared schema. | Timestamps, LSN and mask fields, operation codes, and nullable fields satisfy the adopted type and value rules. |
| 8 | Classify defects and route the result. | Every defect names the package, file or row, failed check, and disposition. |

## Defect handling

Reject a package when archive or control-record defects invalidate the batch. Route file and row defects through the suite's import policy and preserve expected and observed counts for reconciliation. Apply the contract's nullability rules to optional CDC fields.

Use [CSV ingestion diagnostics](https://github.com/visionarycoder/vc.Agentic/blob/261a7420d38331b37f7df3c8dacddaec0b79bcb6/.agents/skills/csv-ingestion-diagnostics/SKILL.md) for row parsing and schema errors. Use [ZIP batch analysis](https://github.com/visionarycoder/vc.Agentic/blob/261a7420d38331b37f7df3c8dacddaec0b79bcb6/.agents/skills/zip-batch-analysis/SKILL.md) to inventory mixed archives. Follow the consuming suite's import design for duplicate handling and batch commits.
