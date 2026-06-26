---
name: game-dev-orchestrator
description: Guide Codex/ChatGPT through Godot 4 game development using a docs-driven workflow for feature design, task planning, backlog and milestone execution, architecture boundary review, Core/domain rules versus Godot scene/network/presentation separation, task logging, validation, and handoff prompts. Use for Godot game projects when asked to continue the next task, plan or implement a feature, review authority boundaries, write or update feature design docs, coordinate Core/Godot scene/network/UI work, choose GUT/GdUnit4/editor/headless smoke checks, create task logs, or prepare a validated handoff without relying on stale memory.
---

# Game Dev Orchestrator

Use this skill to coordinate Godot 4 game development projects that rely on living docs, explicit architecture boundaries, feature design, milestone execution, validation, and task logs.

Always treat the current project's docs as the source of truth. This skill describes the method; it does not replace project-specific rules, gameplay, values, APIs, paths, Godot version, or milestone status.

## Default complexity gate

Classify the request before running the full workflow.

- For simple/minor tasks such as typo fixes, wording edits, read-only lookups, single-file display tweaks, or obvious local bugs, use the fast path: read only the directly relevant file or doc, make the smallest change if requested, run the narrowest useful validation, and report the result. Do not create feature docs, task logs, backlog updates, generated indexes, or commits unless the project rules or user explicitly require them.
- For ordinary feature slices, read the docs needed to confirm scope and boundaries, implement one verifiable slice, and validate that slice.
- Use the full orchestrator workflow only for new systems, Core/rules changes, cross-layer behavior, authority/network risks, milestone execution or closeout, task-log/handoff requests, or explicit user requests for planning, docs sync, validation evidence, or commits.

## Quick start workflow

1. Classify the request with the default complexity gate.
2. Read the project's `docs/README.md` or nearest docs index first unless the task clearly qualifies for the fast path.
3. Identify the task type: feature design, next milestone execution, implementation, architecture review, validation, task log, or handoff.
4. Read only the 1 to 3 source docs directly needed for this task.
5. Check the authority boundary before proposing or editing code.
6. For new features, write or update feature design before implementation.
7. For implementation, split work into verifiable slices and run the narrowest useful tests.
8. Record validation and handoff state in the project's task log process when files changed and required.
9. Report what changed, what was verified, residual risks, and the next actionable step.

## How to choose which docs to read

Start with the project docs map, then load only the relevant source files:

- Project scope or MVP: `docs/00_PROJECT_BRIEF.md`.
- Gameplay facts and rules: `docs/01_GAME_DESIGN.md` or the project-designated rules source.
- Backlog, priority, blockers: `docs/02_BACKLOG.md`.
- Architecture, tests, Git, logging, validation: `docs/03_DEV_WORKFLOW.md`.
- Current folders and ownership: `docs/04_PROJECT_STRUCTURE.md`.
- Feature design index: `docs/06_FEATURE_DESIGN.md`.
- Specific feature: `docs/features/Fxxx-*.md`.
- Next task or milestone: `docs/tasks/MVP_EXECUTION_ORDER.md`, `docs/tasks/README.md`, then the current `docs/tasks/Mxx*.md`.

For details, read [references/docs-map.md](references/docs-map.md) and [references/ai-context-strategy.md](references/ai-context-strategy.md).

## Common user intents and what to output

- "Continue the next task": read execution order, backlog, workflow, then the current milestone; output scope, acceptance criteria, planned slices, validation commands, and any blocker.
- "Design a feature": create or update a feature doc with goal, non-goals, affected layers, authority risk, player flow, config/data, acceptance criteria, tests, and next steps.
- "Implement/fix this": confirm the relevant docs and boundary, use TDD for Core/rules changes, implement the smallest verifiable slice, validate, and update task logs if required.
- "Review architecture/boundaries": lead with risks and file references; classify each concern as Core/domain, authority runtime, network adapter, Godot scene/node, UI, or presentation.
- "Prepare handoff": summarize changed files, validation evidence, logs/generated docs status, manual playtest needs, and remaining risks.
- "Initialize a new game project": use [assets/game-dev-project-template](assets/game-dev-project-template/) and follow [references/project-template-guide.md](references/project-template-guide.md).

## Architecture boundary review checklist

Use the project's exact Godot and networking terms, but keep this generic model:

- Players/clients express input intent.
- The authority runtime, host, server, or local simulation adjudicates outcomes.
- Core/domain/rules code owns deterministic gameplay rules.
- Network/adapters translate input, state snapshots, and events.
- Godot scenes/nodes/presentation/UI render feedback, animation, audio, VFX, and controls.

Do not let UI, controllers, nodes, views, scene scripts, autoloads, multiplayer synchronizers, PackedScenes, or presentation scripts decide damage, collection, victory, economy, death, inventory, save results, or other core outcomes.

Godot example:

```text
Player or client can request, local authority/host/server adjudicates, Core owns rules, Godot multiplayer/adapters synchronize, scenes and UI present.
```

For the full checklist, read [references/authority-boundaries.md](references/authority-boundaries.md).

## Feature design workflow

Before adding a new feature:

1. Check the feature index and current rules source.
2. Create or update `docs/features/Fxxx-*.md`.
3. Include status, priority, affected layers, authority risk, goal, non-goals, player flow, layer boundaries, data/config, acceptance criteria, tests, and next steps.
4. Keep feature docs about "what, why, experience, boundaries, and acceptance".
5. Keep task docs about "when, prerequisites, validation, commits, and logs".
6. Refresh generated feature boards if the project has tooling.

See [references/feature-design-workflow.md](references/feature-design-workflow.md).

## Task execution workflow

For milestone or backlog work:

1. Read execution order, backlog, workflow, then the selected task file.
2. Confirm scope, inputs, acceptance criteria, affected layers, and validation strategy.
3. Split complex tasks into small verifiable slices.
4. Use narrative TDD for Core/domain rules.
5. Prefer runnable smoke tests for network or multiplayer work.
6. Preserve manual playtest checkpoints for presentation and feel.
7. Avoid implementing unrequested P1/P2 work.

See [references/task-execution-workflow.md](references/task-execution-workflow.md).

## Testing and validation workflow

- Core/domain rules: fast deterministic unit tests first.
- Narrative TDD: Given / When / Then comments belong in the real `*Tests` file with Arrange / Act / Assert and assertions.
- Do not add empty `*BddTests` placeholder files.
- Godot/editor work: run the relevant GUT/GdUnit4, editor, headless, export-preset, scene-smoke, or project-specific validation.
- Network work: include host/client startup, join, input delivery, state sync, and event relay smoke checks when applicable.
- Presentation work: include manual playtest notes when automation cannot judge feel or layout.
- Boundary changes: run or explain Core dependency checks.

See [references/testing-and-validation.md](references/testing-and-validation.md).

## Task log / handoff workflow

When project rules require logs after file changes:

1. Create or update one task log source under `docs/tasks/logs/YYYY/MM/*.json`.
2. Record reason, files, impact, validation commands/results, manual checks, and commit state.
3. Regenerate task log indexes or HTML with project tools.
4. Treat generated JSON/HTML as outputs, not hand-edited truth.
5. Commit locally only when the user or project rules explicitly require it; never push unless asked.

When writing or updating development workflow / dev specification docs, state that Git commit messages should use Chinese. If a diff touches many files, split the work into multiple topic-focused commits instead of making one oversized commit.

See [references/task-log-workflow.md](references/task-log-workflow.md).

## What not to do

- Do not use this skill's examples as project facts.
- Do not read all docs or historical logs by default.
- Do not copy full gameplay rules into backlog, tasks, feature docs, or task logs.
- Do not hand-edit generated feature boards, changelog indexes, or HTML.
- Do not move authority decisions into UI, presentation, network adapters, views, or controllers.
- Do not create new milestone scope just because a feature doc changed.
- Do not skip validation evidence; record blockers explicitly when validation cannot run.
- Do not push or rewrite unrelated user changes unless the user explicitly asks.
