# Task Log Schema Guide

## Read the project schema first

Open the target project's task-log schema, commonly `docs/tasks/schemas/task-log.schema.json`. Treat it as the authority for field names, required fields, value types, date formats, enums, and nested object shapes. Do not hard-code this skill's neutral template over the project schema.

Use official JSON Schema concepts: `required` controls mandatory fields, `type` controls JSON value shape, `enum` or `const` restrict values, `pattern` and `format` constrain strings, and `items`/`properties` describe arrays and objects. JSON dates are strings, so follow the schema's exact date or date-time format.

## Common field mapping

Map the following concepts to the project's actual field names:

- Title: short human-readable task title.
- Summary: one or two sentences describing the result.
- Task references: milestone, issue, task id, or task doc path.
- Feature references: feature id/doc path when relevant.
- Changed files: path, action, and note for each meaningful file.
- Affected layers: Core/Domain/Rules, Authority Runtime, Network, Engine, UI, Presentation, Tools, Persistence, Docs, Tests.
- Authority impact: whether the change affects authoritative outcomes and where those outcomes are decided.
- Validation: commands, working directory if useful, result, relevant output summary, failure reason, follow-up.
- Risks: known limitations, incomplete verification, or boundary risks.
- Follow-ups: next concrete actions.
- Generated artifacts: refreshed derived files and generator command.
- Commit info: message/hash/status only when available or requested.
- Agent/author: actor name if the schema supports it.

For example, one project may use `files`, `impact`, `verification`, and `commit`; another may use `changed_files`, `risks`, `tests`, and `commit_info`. Follow the target schema.

## Required fields and types

- Fill every `required` field. If a value is unknown, use a clear placeholder allowed by the schema, such as `"Pending commit"` or `"Not run: reason"`.
- Preserve arrays and objects as arrays and objects. Do not collapse them into strings for convenience.
- Respect enum values exactly, including capitalization and language.
- Match date patterns exactly. If the schema requires timezone and seconds, include both.
- Avoid absolute local paths unless the project schema explicitly expects them.

## Validation failures

When schema validation fails:

1. Read the first failing field and compare it with the schema's type, required, enum, pattern, or object shape.
2. Fix the source log, not generated artifacts.
3. Re-run the project's validation command.
4. If many failures appear after copying a template, map the template fields to the project schema instead of changing the schema.

If the project has no schema, create a draft log and recommend a schema. Do not introduce a new schema or restructure the project unless the user asks.
