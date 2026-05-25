# Scripts

This skill is instruction-first. Prefer the target project's own task-log tools when available.

The copied Python scripts are lightweight examples derived from a generic game project template. They assume the target project has this default layout unless overridden by command-line options:

- `docs/tasks/logs/`
- `docs/tasks/schemas/task-log.schema.json`
- `docs/tasks/ai-change-log.json`
- `docs/tasks/AI_CHANGELOG.html`

## Included scripts

- `new_task_log.py`: creates a single structured source task log JSON file.
- `validate_task_logs.py`: validates source logs against the expected schema and local checks.
- `generate_ai_changelog.py`: generates JSON and HTML changelog artifacts from source logs.
- `update_task_logs.py`: runs validation, generation, and output consistency checks.
- `test_task_logs.py`: verifies source logs and generated outputs are consistent.
- `task_log_lib.py`: shared helpers used by the scripts.

## Example usage in a target project

```powershell
python .agents/skills/game-task-log-manager/scripts/new_task_log.py --title "Task title" --actor "codex" --slug "short-slug" --logs-root "docs/tasks/logs"
python .agents/skills/game-task-log-manager/scripts/validate_task_logs.py --logs-root "docs/tasks/logs" --schema-path "docs/tasks/schemas/task-log.schema.json"
python .agents/skills/game-task-log-manager/scripts/update_task_logs.py --logs-root "docs/tasks/logs" --schema-path "docs/tasks/schemas/task-log.schema.json" --json "docs/tasks/ai-change-log.json" --html "docs/tasks/AI_CHANGELOG.html"
```

If the target project already has equivalent tools under `tools/`, use those project tools instead. See `../references/tooling-adapter.md`.
