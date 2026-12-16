---
title: Agent Assets
doc_type: index
status: active
last_updated: 2026-12-04
---

# Agent Assets

Start with [AGENTS.md](../AGENTS.md). This folder contains scoped guidance, skills and prompts. Harness adapters are at the repository root and in `.claude/`, `.codex/`, and `.gemini/`. OpenCode loads [[AGENTS]] natively. GitHub Copilot adapters remain under `.github/` because GitHub discovers those files there. GitHub Actions workflows also remain in `.github/workflows/`.

## Harness entry points

- [[AGENTS]] is the canonical repository guidance.
- [[CLAUDE]] and `.claude/settings.json` configure Claude Code.
- [[GEMINI]] and `.gemini/settings.json` configure Gemini CLI.
- `.codex/hooks.json` configures the Codex startup hook.
- [.github/hooks/entry.json](../.github/hooks/entry.json) configures the GitHub Copilot startup hook.
- OpenCode discovers [[AGENTS]] automatically.

- [[copilot-instructions]]
- [[repo-standards]]
- [[instructions/README]]
- [[prompts/README]]
- [[skills/README]]
- [[skills-index]]
- [[versioning]]
