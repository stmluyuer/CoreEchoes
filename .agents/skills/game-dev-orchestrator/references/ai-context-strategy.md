# AI Context Strategy

## Minimal context principle

Read enough to act correctly, not everything that exists.

1. Read `docs/README.md` first to locate authoritative sources and generated files.
2. Read the 1 to 3 source docs directly relevant to the task.
3. Read a specific feature or milestone file only when the task touches it.
4. Avoid reading historical logs unless the user asks for history or the current task depends on a prior decision.
5. Avoid reading generated HTML/JSON unless checking generator output or a visual index.

## Do not rely on memory

Project facts change. Before implementation, verify current paths, rules, values, status, and validation commands from the current repo docs.

Use remembered context only as a hint for what to read next.

## Conflict handling

When docs conflict:

1. Find the information boundary in `docs/README.md`.
2. Prefer the doc designated as the source of truth for that fact.
3. Fix the source first.
4. Update other references to point to the source or summarize briefly.
5. Do not duplicate long rules to "resolve" the conflict.

## Duplication control

- Gameplay rules should not be copied into backlog, task files, feature docs, or logs.
- Workflow rules should not be copied into every milestone.
- Feature docs may reference gameplay rules, but should focus on the feature's boundary, flow, config, acceptance, and tests.
- Task logs record the outcome of a completed change, not a new source of future requirements.

## Suggested reading sets

- New feature: `docs/README.md`, `docs/06_FEATURE_DESIGN.md`, relevant rules/design doc, optional existing `Fxxx`.
- Continue next task: `docs/README.md`, `docs/tasks/MVP_EXECUTION_ORDER.md`, `docs/02_BACKLOG.md`, `docs/03_DEV_WORKFLOW.md`, then current `Mxx`.
- Core rules change: `docs/README.md`, rules source, workflow doc, relevant feature/task.
- Network/multiplayer change: `docs/README.md`, workflow doc, relevant task/feature, networking docs if the project has them.
- UI/presentation change: `docs/README.md`, feature doc or UI design source, workflow validation/manual-playtest rules.
