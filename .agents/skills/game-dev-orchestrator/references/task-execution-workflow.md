# Task Execution Workflow

## "Continue the next task"

When the user asks to continue:

1. Read `docs/tasks/MVP_EXECUTION_ORDER.md`.
2. Read `docs/02_BACKLOG.md`.
3. Read `docs/03_DEV_WORKFLOW.md`.
4. Identify the recommended/current milestone.
5. Read only that milestone file and any directly referenced feature/rule docs.
6. Output scope, prerequisites, affected layers, authority risks, validation plan, and the first slice.

Do not jump to a later milestone because it looks interesting. Do not implement P1/P2 work unless the current milestone or user asks for it.

## Choosing work from backlog and order

Prefer this sequence:

1. Explicit user request.
2. Current blocking issue for the active milestone.
3. Recommended next task in execution order.
4. Highest-priority unblocked backlog item.
5. A small enabling slice that produces validation evidence.

If docs disagree, use the docs map to identify the source of truth before editing.

## Verifiable slices

Break complex work into slices with:

- A clear behavior or artifact.
- A small set of files.
- A boundary statement.
- A validation command or manual check.
- A task log entry when the slice changes files.

Good slice examples:

- Add a Core rule test and minimal implementation.
- Add adapter mapping without UI polish.
- Add host/client smoke path for one input command.
- Add UI state display backed by authoritative state.
- Add a build wrapper and verify it produces logs/results.

## Subtask prompt pattern

Use this when generating prompts for Codex/Cursor/subagents:

```text
Task: [one verifiable slice]

Read first:
- docs/README.md
- [1-3 relevant source docs]
- [one feature or milestone file if needed]

Authority boundary:
- [who requests]
- [who adjudicates]
- [who synchronizes]
- [who presents]

Scope:
- Do:
- Do not:

Validation:
- [commands]
- [manual checks]

Handoff:
- Update task log if files changed.
- Report changed files, validation evidence, blockers, and next step.
```

## Execution checklist

- Confirm project facts from docs, not memory.
- Confirm whether Core/rules TDD is required.
- Confirm generated files are regenerated, not hand-edited.
- Keep implementation inside the current slice.
- Preserve unrelated user changes.
- Report blocked validation with concrete reason and next recovery step.
