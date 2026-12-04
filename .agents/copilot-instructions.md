---
title: Copilot Instructions
doc_type: policy
status: active
last_updated: 2026-12-04
version: 1.8.0
---

# GitHub Copilot Instructions

Read [AGENTS.md](../AGENTS.md) first. Its repository scope, active assignment, current build settings and serialized verification procedure apply to Copilot. For scoped extensions see the [instruction index](instructions/README.md) and [base guidance](instructions/copilot-instructions.md). Load only applicable instructions and skills.

## Assignment boundaries

- Work only on the authorized task. Respect host permissions and existing user edits. A directory name does not authorize commands or deployments.
- Obtain explicit authorization for remote pushes, production configuration changes, deletion of more than ten files or expanding the assigned scope. Do not create new top-level folders without direction.
- Keep temporary analysis in the ignored scratch area. Remove only your own temporary files.
- Locate projects through `vc.Ifx.slnx`. Use `src/ifx` for the consolidated runtime and `src/Ifx.Roslyn*` for compiler and reporting projects. Use `tests/`, `performance/` and `scripts/` for their respective purposes.
- Keep guidance in `.agents/`, GitHub discovery adapters and workflows in `.github/`, and long-form documentation in `docs/`. Reference shared vc.Agentic skills without duplicating them. Follow the [front matter standard](instructions/frontmatter-standard.instructions.md) and synchronize solution Markdown membership.

## Implementation and review

- Apply the [C# guidance](instructions/csharp.instructions.md) within the language settings selected by the build. Check API availability against each target framework. Roslyn compatibility constrains usable APIs independently of C# syntax.
- Use local naming patterns within the root conventions. Preserve existing public names unless a migration is authorized. Document public APIs and preserve cancellation and structured logging.
- Check [testing and coverage](instructions/testing.instructions.md), [repository standards](repo-standards.md) and [versioning](versioning.md). Report actual commands, failures and unmeasured gates. Keep changes scoped and use conventional commits.

### Hard Limits

- **Do not** generate code that writes credentials, tokens, secrets, or keys as plaintext in any file. Always reference environment variables or Azure Key Vault / App Configuration references.
- **Do not** suggest committing `.env` files, `*.pem`, `*.key`, or `*.tfvars` containing real values.
- **Do not** generate code that disables security controls (e.g., `ssl_verify=False`, `--insecure`, `rejectUnauthorized: false`) without explicit approval and a documented reason.
- **Do not** generate recursive delete operations targeting paths with variables unless the variable is clearly scoped and safe.
- **Do not** suggest production database mutations (`UPDATE`/`DELETE`/`DROP` without `WHERE` or `LIMIT`) without a preceding dry-run query.

### Prohibited Command Actions

- **Do not** propose new command classes (e.g., new `deploy:*`, `migrate:*`, or `release:*` script families) unless the user has explicitly defined that class in this session.
- **Do not** suggest commands that write outside the authorized assignment.
- **Do not** suggest global package installs (`npm install -g`, `pip install` without a virtualenv, `brew install`) without explicit instruction.
- **Do not** chain destructive commands (`rm -rf`, `git push --force`, `DROP TABLE`) in a single suggestion. Surface them individually with inline comments explaining the effect.
- **Do not** generate `curl | bash` or equivalent remote-execution patterns.
