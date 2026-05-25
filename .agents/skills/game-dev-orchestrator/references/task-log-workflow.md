# Task Log Workflow

Use task logs when the project requires traceability for AI-assisted changes.

## Sources and generated outputs

Source:

- `docs/tasks/logs/YYYY/MM/*.json`

Generated outputs:

- `docs/tasks/ai-change-log.json`
- `docs/tasks/AI_CHANGELOG.html`
- Optional local SQLite/cache files

Do not hand-edit generated outputs. Update the source log and rerun the project generator.

## When to log

Log after modifying:

- Production code.
- Tests.
- Scenes, PackedScenes, assets, project.godot, export presets, or config.
- Build/check/generation/migration scripts.
- Docs that affect workflow, architecture, task rules, validation, or handoff.

Pure read-only analysis or wording-only notes may not need a log unless the project says otherwise.

## Suggested JSON fields

Adapt to the project's schema:

```json
{
  "schemaVersion": 1,
  "id": "YYYYMMDD-HHMMSS-actor-slug",
  "date": "YYYY-MM-DD HH:MM:SS +08:00",
  "actor": "codex",
  "title": "Short task title",
  "priority": "P0/P1/P2 or project value",
  "layer": "Core / Authority / Network / Godot / Scene / UI / Docs / Tools",
  "authority": "What authority boundary changed or was preserved",
  "clientDecisionAllowed": "No, or a narrow documented exception",
  "status": "completed / blocked / partial",
  "category": "feature / bugfix / docs / tools / validation",
  "summary": "One sentence outcome",
  "reason": ["Why this change was made"],
  "files": [
    {"path": "path/to/file", "action": "added/modified/deleted", "note": "short note"}
  ],
  "impact": ["Behavior, architecture, validation, or workflow impact"],
  "verification": [
    {"command": "command or manual scenario", "result": "passed/failed/blocked with evidence"}
  ],
  "commit": {
    "hash": "",
    "message": "Local commit message or reason not committed",
    "note": "Not committed because user did not request it"
  },
  "next": ["Optional follow-up"]
}
```

## Closing checklist

- One source log describes the task.
- Validation commands/results are recorded.
- Manual playtest gaps are recorded when relevant.
- Generated changelog/index files were regenerated if the project has tooling.
- Source log and generated outputs are included in the same local commit when committing.
- Local build/cache files are not committed.
- Do not push unless explicitly requested.

## Small-fix fast path

For low-risk display, initialization, or adapter fixes:

1. Identify root cause.
2. Make the smallest fix.
3. Run the narrowest validation.
4. Record any manual playtest point.
5. Add/update one task log.
6. Avoid building large new test infrastructure just for the small fix; log the gap instead.
