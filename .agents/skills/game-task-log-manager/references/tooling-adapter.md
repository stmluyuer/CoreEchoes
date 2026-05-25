# Tooling Adapter

## Existing Python tools

If the target project has Python task-log tools:

- Read `--help` and nearby README files.
- Prefer project tools over bundled scripts.
- Do not rewrite generator or validator logic unless asked.
- Do not hard-code project-specific absolute paths into this skill.
- Pass path arguments when tools support them.

Typical commands:

```powershell
python tools/new_task_log.py --title "Task title" --actor "codex" --slug "short-slug"
python tools/validate_task_logs.py
python tools/generate_ai_changelog.py
python tools/update_task_logs.py
```

## No tools available

If no task-log tools exist:

- Generate a JSON draft that follows the discovered schema or project convention.
- Recommend a validator/generator workflow.
- Suggest a draft schema only when useful.
- Do not add dependencies or restructure the project unless the user requests it.

## Windows and POSIX differences

- Preserve existing `.ps1`, `.bat`, `.sh`, or Python scripts.
- Do not change PowerShell execution policy as a side effect.
- Record command failures and environment limitations.
- Use PowerShell-friendly paths in Windows projects and POSIX-friendly commands in POSIX projects.

## Scripts copied into a skill

Only copy scripts into this skill when they are generic, lightweight, parameterized, and free of project history. Do not copy historical logs, generated changelog history, SQLite databases, caches, screenshots, docx files, audio/video, scenes, or other large project assets.
