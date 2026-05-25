# Project Template Guide

The reusable template lives in:

```text
assets/game-dev-project-template/
```

Use it to bootstrap docs, tools, and AI collaboration rules for a new game project.

## Initialize a project

1. Copy `assets/game-dev-project-template/AGENTS.md`, `docs/`, and `tools/` into the target repo.
2. Replace placeholders:
   - `[PROJECT_NAME]`
   - `[GAME_ONE_LINE]`
   - `[TARGET_PLATFORM]`
   - `[TEAM_SIZE]`
   - `[AUTHORITY_MODEL]`
   - Any sample MVP, milestone, path, namespace, or build method.
3. Fill in `docs/00_PROJECT_BRIEF.md`, `docs/01_GAME_DESIGN.md`, and `docs/02_BACKLOG.md` before implementation.
4. Adapt `docs/03_DEV_WORKFLOW.md` to the Godot version, language choice, test runner, networking model, Git rules, validation commands, and logging policy.
5. Adapt `docs/04_PROJECT_STRUCTURE.md` to the repo.
6. Replace example feature and task content with the project's first real feature/milestone.
7. Run the template tools from the target repo root.

## Source files

These are intended to be edited:

- `AGENTS.md`
- `README.md`
- `docs/README.md`
- `docs/00_PROJECT_BRIEF.md`
- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/03_DEV_WORKFLOW.md`
- `docs/04_PROJECT_STRUCTURE.md`
- `docs/05_DEBUG_CONSOLE_DESIGN.md`
- `docs/06_FEATURE_DESIGN.md`
- `docs/features/TEMPLATE-feature-design.md`
- `docs/features/F001-example-vertical-slice.md`
- `docs/features/README.md`
- `docs/tasks/TEMPLATE_MILESTONE.md`
- `docs/tasks/MVP_EXECUTION_ORDER.md`
- `docs/tasks/README.md`
- `docs/tasks/logs/YYYY/MM/*.json`
- `docs/tasks/schemas/task-log.schema.json`
- `tools/*.py`
- `tools/*.ps1`
- `tools/README.md`

## Generated examples

The template may include lightweight generated examples:

- `docs/features/feature-index.json`
- `docs/features/FEATURES.html`
- `docs/tasks/ai-change-log.json`
- `docs/tasks/AI_CHANGELOG.html`

They are included only to show expected output shape. They are generated examples, not authoritative project facts. Regenerate them after replacing the source docs/logs.

## What to remove or avoid

- `__pycache__`
- Historical logs beyond a tiny template example.
- Current project's real gameplay rules, values, screenshots, binaries, docx files, or proprietary assets.
- Generated files copied from a real project as if they were source.
- Godot/editor cache and build folders such as `.godot`, `.import`, `.mono`, `build`, `Logs`, `Temp`, or equivalent.

## First validation

From the new project root, run what exists for the template:

```powershell
python tools/update_feature_docs.py
python tools/update_task_logs.py
python tools/test_feature_docs.py
python tools/test_task_logs.py
```

If a command cannot run because Python, dependencies, or paths are not available, record the blocker in the task log or handoff.
