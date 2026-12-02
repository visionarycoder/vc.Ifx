---
title: Copilot-Guided Development
doc_type: guide
status: active
last_updated: 2026-12-02
---

# Copilot-Guided Development

For repository purpose, package selection, and consumption instructions, see the [root README](../README.md).

This guide summarizes how GitHub Copilot uses the repository's custom instructions for C#, Angular, database projects, and Playwright testing.

## Instruction Files

Language-specific guidance is stored in `.github/instructions/`:

| File | Purpose |
| --- | --- |
| `csharp.instructions.md` | C# and .NET conventions using MSTest |
| `database.instructions.md` | SQL and schema design |
| `angular.instructions.md` | Angular and TypeScript standards |
| `playwright.instructions.md` | Playwright testing for UI layers |
| `testing.instructions.md` | Data-driven unit and integration test setup |

Global behavior is defined in `.github/copilot-instructions.md`.

## Testing Standards

- C# unit and integration tests use xUnit or MSTest, as specified by the project.
- UI testing uses Playwright.
- Data-driven testing is encouraged across domains.

## Security Practices

- Do not commit secrets or credentials.
- Use environment variables prefixed with `APP_`.
- Do not hardcode connection strings or API keys.

## Copilot Behavior

Copilot is instructed to:

- Follow Microsoft practices and conventions for C# and .NET.
- Write idiomatic code for the target language and framework.
- Prioritize readability and maintainability.
- Avoid deprecated or insecure patterns.
- Respect naming conventions and file scopes.
- Keep edits minimal and scoped unless the task requires broader changes.

## Getting Started

1. Review the relevant instruction files in `.github/instructions/`.
2. Follow the project's testing and formatting standards.
3. Use conventional commit messages such as `feat:`, `fix:`, `test:`, `docs:`, `style:`, `refactor:`, `perf:`, `build:`, `ci:`, `chore:`, and `revert:`.
4. Run the applicable checks before submitting a pull request.

## Collaboration

When instructions conflict or appear incomplete, propose an update to the relevant `.instructions.md` file through a pull request.
