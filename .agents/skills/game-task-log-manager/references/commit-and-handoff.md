# Commit And Handoff

## Commit pre-check

Before preparing or making a local commit:

- Source task log has been added or updated when project rules require it.
- Schema validation passes, or the failure is documented and accepted.
- Generated artifacts are refreshed, or the reason they were not refreshed is recorded.
- Tests and validation are recorded with concrete evidence.
- `git diff` contains no unrelated files.
- Generated files are consistent with source logs.
- No `__pycache__`, `.pytest_cache`, temporary logs, local caches, SQLite databases, personal paths, or machine-only files are included.

Commit only when the user explicitly asks or the current project policy and user instruction both allow it. Do not push unless the user explicitly asks.

## Commit summary template

- Title: concise project-style commit title.
- Body bullets: what changed and why.
- Tests: commands and results.
- Task log path: source log path.
- Generated artifacts: refreshed derived files.
- Risks: not-run validations or follow-ups.

## Handoff report template

- Completed: short result summary.
- Files changed: main files or categories.
- Task log: new/updated source log path.
- Validation: commands and results.
- Generated artifacts: refreshed outputs or reason not refreshed.
- Not run / reasons: explicit gaps.
- Follow-ups: concrete next actions.
- Commit status: not committed, committed with message/hash, or commit not requested.
