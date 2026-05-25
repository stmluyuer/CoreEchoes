---
name: game-task-log-manager
description: Use for Godot game development task logs, AI changelog updates, structured JSON task records, validation evidence, generated changelog artifacts, task completion reports, commit summaries, handoff reports, schema validation, and docs-driven Godot development after coding, testing, docs, tooling, asset, scene, UI, network, or Core/domain changes.
---

# Game Task Log Manager

## Purpose

Create, update, validate, and summarize task logs for docs-driven Godot projects. Use this skill after a Godot development task changes GDScript, C#, tests, assets, scenes, resources, `project.godot`, export configuration, docs, or tooling, or when the user asks to record validation, refresh AI changelog artifacts, prepare a commit summary, or produce a handoff report.

Project facts come from the target project's current docs and task-log schema. The templates and examples bundled here are Godot-first neutral starting points, not facts about any specific game. If a project schema conflicts with a template in this skill, follow the project schema.

Use `game-dev-orchestrator` for project-wide planning and task selection. Use `game-feature-doc-writer` for feature design documents. Use this skill only for task records, changelog artifacts, validation evidence, commit summaries, and handoff reports.

## Quick start

1. Read the project's task-log docs and schema. Start with likely files such as `README.md`, `project.godot`, `docs/README.md`, `docs/03_DEV_WORKFLOW.md`, `docs/tasks/README.md`, `docs/tasks/schemas/task-log.schema.json`, and tool READMEs.
2. Inspect `git diff`, changed files, recent Godot validation commands, and the user's summary. If the user only says "record this", draft from available evidence and list assumptions instead of stopping.
3. Create or update one source task log according to the project schema.
4. Record validation concretely. Never invent tests or manual verification.
5. Run the project's generator/validator to refresh derived artifacts such as AI changelog JSON/HTML.
6. Prepare a handoff report and, only if explicitly requested, a local commit summary. Do not push unless the user explicitly asks.

## Inputs this skill expects

- User summary, task or bug description, and requested handoff/commit scope.
- `git diff`, `git status`, changed file list, and relevant task/feature docs.
- Project task-log schema and existing log examples.
- Godot validation commands, results, failure reasons, and manual verification notes.
- Generated artifact workflow and available project tools.

## Outputs this skill can produce

- New or updated structured JSON task log.
- Schema review and suggested patch for an existing log.
- Validation record with commands, working directory, results, and follow-ups.
- Refreshed AI changelog artifacts using project tools.
- Commit summary, not a commit unless the user explicitly asks.
- Handoff report covering completed work, files, log path, validation, generated artifacts, risks, follow-ups, and commit status.

## How to find the project's task log system

Look for `project.godot`, `docs/tasks/README.md`, `docs/tasks/schemas/task-log.schema.json`, `docs/tasks/logs/`, `tools/README.md`, `tools/new_task_log.py`, `tools/update_task_logs.py`, `tools/validate_task_logs.py`, `tools/generate_ai_changelog.py`, `addons/gut`, `addons/gdUnit4`, `.csproj`, `package.json`, `pyproject.toml`, or script folders. Prefer the target project's tools over bundled examples. See [references/tooling-adapter.md](references/tooling-adapter.md).

## New task log workflow

Use this when the task is a new work slice, touches a new file range, fixes a separate issue, records a hotfix/rollback, or completes a distinct AI/Codex task. Read [references/task-log-standard.md](references/task-log-standard.md), [references/task-log-schema-guide.md](references/task-log-schema-guide.md), and [references/task-log-intake.md](references/task-log-intake.md) as needed.

Base the log on actual evidence: `git diff`, changed files, task spec, feature spec, Godot validation commands/results, project schema, and the user's summary. Include assumptions and missing facts explicitly.

## Existing task log update workflow

Update an existing log when the same task slice only needs missing validation, a corrected file list, a clearer risk note, or an amendment for an omission. Create a new log when the work is a new slice, a rollback, or a hotfix. Follow [references/task-log-lifecycle.md](references/task-log-lifecycle.md).

## Validation recording workflow

Record validation with concrete commands and results. Include "not run" only with an explicit reason such as Godot binary unavailable, requires editor/manual play, docs-only change, user asked not to run tests, or unrelated existing failure. Do not write vague results like "tested", "works", "looks fine", or "N/A" unless the schema forces a short value and a nearby note explains the evidence. Never fake test results. See [references/validation-recording.md](references/validation-recording.md).

## Godot notes

- Treat `res://` paths, `.tscn`, `.scn`, `.gd`, `.cs`, `.tres`, `.res`, `project.godot`, `export_presets.cfg`, and `addons/` changes as first-class log evidence.
- Record whether a change affects Core/domain rules, Godot scene/node integration, Autoload/runtime services, UI `Control` trees, resources, imports, export presets, tools, docs, or tests.
- Prefer the project's established validation path. Common examples include opening the project in Godot 4.x, running a scene smoke test, running `godot --headless --path <project>`, running a project test runner such as GUT or GdUnit4, running `dotnet test` for Godot C# code that is isolated from engine APIs, or checking Markdown/schema generators.
- Do not claim editor, scene, or export validation unless the command or manual check actually ran.

## Generated artifacts workflow

Treat task logs and schemas as sources. Treat AI changelog JSON/HTML, SQLite imports, dashboards, and index JSON as generated artifacts unless project docs say otherwise. After editing source logs, run project tools to refresh artifacts. Do not hand-edit generated artifacts when tools are available. See [references/generated-artifacts-workflow.md](references/generated-artifacts-workflow.md).

## AI changelog workflow

Use task logs as the source for AI changelog entries. Check that refreshed JSON/HTML includes the new entry, correct date, correct task id/path, readable text, and no large unrelated diff. See [references/ai-changelog-workflow.md](references/ai-changelog-workflow.md).

## Commit and handoff workflow

Prepare commit summaries when useful, but commit only when the user explicitly asks. Use the project's commit language; if no convention exists and the user prefers Chinese, use Chinese. Never push unless the user explicitly asks. Before any commit, check that source log, generated artifacts, code/docs/tests, and validation evidence are in the same intended scope. See [references/commit-and-handoff.md](references/commit-and-handoff.md).

## Small fix workflow

For small fixes, keep the workflow tight: identify the issue, make the smallest change, run the narrowest useful validation, add or update a task log, refresh generated artifacts, and report briefly. Docs-only typo fixes still need a log when the project says docs changes are recorded. See [references/small-fix-workflow.md](references/small-fix-workflow.md).

## What not to do

- Do not turn task logs into feature design docs, full milestone plans, gameplay rule archives, or project control documents.
- Do not duplicate project-specific characters, values, items, maps, victory rules, or historical task facts into reusable logs or templates.
- Do not overwrite the target project's schema with this skill's neutral template.
- Do not hand-maintain generated artifacts when project tools can generate them.
- Do not fabricate tests, manual play results, commit hashes, or validation output.
- Do not copy logs, full changelog history, SQLite databases, `.godot/` import caches, export packages, screenshots, docx files, or large binaries into this skill.

## Reference file map

- [references/task-log-standard.md](references/task-log-standard.md): task log purpose, boundaries, and when to record.
- [references/task-log-schema-guide.md](references/task-log-schema-guide.md): schema-first field mapping and validation fixes.
- [references/task-log-intake.md](references/task-log-intake.md): minimal intake and user-language mapping.
- [references/task-log-lifecycle.md](references/task-log-lifecycle.md): draft-to-archive lifecycle and update/new-log decisions.
- [references/validation-recording.md](references/validation-recording.md): concrete validation evidence rules.
- [references/generated-artifacts-workflow.md](references/generated-artifacts-workflow.md): source versus generated artifact handling.
- [references/ai-changelog-workflow.md](references/ai-changelog-workflow.md): generated AI changelog review.
- [references/commit-and-handoff.md](references/commit-and-handoff.md): commit checklist and handoff structure.
- [references/small-fix-workflow.md](references/small-fix-workflow.md): quick path for small fixes.
- [references/log-review-checklist.md](references/log-review-checklist.md): review categories and conclusions.
- [references/tooling-adapter.md](references/tooling-adapter.md): adapting to project tools and shells.
- [assets/templates/TASK_LOG_TEMPLATE.json](assets/templates/TASK_LOG_TEMPLATE.json): neutral draft JSON shape.
- [assets/templates/TASK_LOG_INTAKE.md](assets/templates/TASK_LOG_INTAKE.md): intake worksheet.
- [assets/templates/HANDOFF_REPORT_TEMPLATE.md](assets/templates/HANDOFF_REPORT_TEMPLATE.md): handoff report skeleton.
- [assets/templates/COMMIT_SUMMARY_TEMPLATE.md](assets/templates/COMMIT_SUMMARY_TEMPLATE.md): commit summary skeleton.
