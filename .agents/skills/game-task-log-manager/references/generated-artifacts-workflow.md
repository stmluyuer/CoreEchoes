# Generated Artifacts Workflow

## Sources and generated files

Common source files:

- `docs/tasks/logs/YYYY/MM/*.json`.
- `docs/tasks/schemas/task-log.schema.json`.
- `docs/tasks/Mxx*.md`.
- Task, feature, backlog, and workflow docs.

Common generated artifacts:

- `docs/tasks/ai-change-log.json`.
- `docs/tasks/AI_CHANGELOG.html`.
- SQLite import databases.
- Dashboard files.
- Index JSON files.
- Other local review panels.

Treat generated artifacts as derived files unless the project explicitly says they are hand-maintained.

## Finding tools

Search for:

- `docs/templates/game-dev-project-template/tools/README.md`.
- `tools/README.md`.
- `tools/update_task_logs.py`, `tools/validate_task_logs.py`, `tools/generate_ai_changelog.py`.
- `package.json` scripts.
- `pyproject.toml`.
- `scripts/`, `tools/`, or CI workflow files.

Prefer project tools over bundled scripts. Do not rewrite generator logic when a project tool exists.

## After running generators

Check that:

- Only expected generated files changed.
- The diff does not rewrite unrelated history.
- No absolute local paths were written.
- No machine-specific temporary data entered the repo.
- Source log count matches generated index count when the tool supports this.
- Text encoding is readable and not mojibake.

If tools cannot run, report the attempted command, failure reason, and manual checks still needed.
