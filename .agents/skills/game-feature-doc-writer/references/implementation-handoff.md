# Implementation Handoff

Use this when a feature doc is ready enough to become an implementation prompt for Codex, Cursor, or another coding agent.

The handoff prompt should ask for the next verifiable slice, not the entire feature if the scope is large.

## Handoff Prompt Format

```md
Use the feature design doc at:

- Feature doc path: `docs/features/Fxxx-kebab-case-title.md`

Goal:

- [Briefly restate the feature goal.]

Non-goals:

- [List exclusions that must not be implemented.]

Affected layers:

- Core / Domain / Rules:
- Authority Runtime / Server / Host:
- Network / Replication / Adapter:
- Engine Integration:
- Presentation / View / Animation / Audio:
- UI / HUD / Menu:
- Persistence / Save / Config:
- Tests:

Authority rules:

- [Who decides outcomes.]
- [What clients/users may request.]
- [Which layers must not decide results.]

Files likely to inspect:

- `README.md`
- `project.godot`
- `docs/README.md`
- `docs/06_FEATURE_DESIGN.md`
- `docs/features/Fxxx-kebab-case-title.md`
- `docs/03_DEV_WORKFLOW.md` or the local architecture/testing source
- `docs/04_PROJECT_STRUCTURE.md` or the local Godot structure source
- `[project-specific code paths discovered from docs]`

Expected implementation slices:

1. Slice A: [Smallest behavior with validation.]
2. Slice B: [Integration or UI/presentation follow-up.]
3. Slice C: [Regression, polish, or cleanup.]

Implement only:

- [The requested slice.]

Tests to add/run:

- Core/domain tests:
- Config/data validation:
- Godot scene/runtime smoke:
- Network host-client or multiplayer peer smoke:
- UI interaction smoke:
- Manual validation:

What not to change:

- [Unrelated systems.]
- [Generated files except via documented tooling.]
- [Authority boundaries.]
- [Project-specific exclusions.]

Required final report:

- Files changed.
- Behavior implemented.
- Validation commands and results.
- Manual checks or blockers.
- Remaining risks and next slice.
```

## Handoff Rules

- Include the feature doc path so the implementer can reload source context.
- Restate authority boundaries in the prompt; do not assume memory.
- Keep "files likely to inspect" as a guide, not a forced edit list.
- Prefer one slice with a measurable endpoint.
- Include tests and manual validation appropriate to affected layers.
- Explicitly say what not to change to prevent scope expansion.
- If feature docs changed, remind the implementer to run the project's feature index tool, not to hand-edit generated boards.
