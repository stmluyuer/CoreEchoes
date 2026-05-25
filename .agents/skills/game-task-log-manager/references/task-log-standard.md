# Task Log Standard

## Purpose

A task log is the structured source record for one real development slice. It captures what an AI, Codex agent, or developer actually changed, which layers were affected, what validation was run, and what risk or follow-up remains.

A task log is not a feature design document, a full changelog article, a replacement for a commit message, or a place to preserve game-specific design facts. It is source data for generated AI changelogs, HTML review panels, SQLite imports, project retrospectives, and audit trails.

## Boundaries

- Task and milestone docs describe scope, acceptance criteria, execution order, and task status.
- Feature docs describe feature goals, player experience, configuration, authority boundaries, and acceptance criteria.
- Backlog docs describe phases, priorities, blockers, and current state.
- Task logs describe what changed in one completed or partially completed work slice.
- AI changelog JSON/HTML, dashboards, SQLite imports, and index JSON are usually generated from source logs.
- Commit messages identify a Git change; they do not replace structured validation and risk records.

## When to add or update a task log

Add or update a single source log when the work:

- Modifies production code, tests, assets, Godot scenes, resources, `project.godot`, export presets, configuration, or data files.
- Modifies docs that affect rules, workflow, architecture, feature specs, task specs, or acceptance status.
- Modifies tooling scripts or generated-artifact workflows.
- Runs important validation whose result should be preserved.
- Fixes a bug or small issue.
- Completes a Codex/AI task slice.
- Touches Core/Domain/Rules, Godot Runtime/Autoload, Server/Host, Client, Multiplayer, Scene/Node integration, UI, Presentation, Tools, Persistence, Docs, or Tests.
- Adjusts backlog, milestone, task status, or acceptance state.

## When a task log may be unnecessary

It is reasonable to skip a task log, while saying so in the final report, when:

- The work was read-only analysis with no file changes.
- The user only asked for advice, a prompt, or planning text and no repository files changed.
- The user explicitly asked not to touch logs.
- The repository has no task-log system and the current task should not create one.

## Evidence order

Prefer objective evidence in this order:

1. `git diff` and `git status`.
2. Changed file list and actions.
3. Task spec or milestone doc.
4. Feature spec, if the work implements or changes a feature.
5. Validation commands and results.
6. Project task-log schema.
7. User-provided summary.

If evidence is incomplete, create a reviewable draft and label assumptions. Do not stop just because a detail is missing.
