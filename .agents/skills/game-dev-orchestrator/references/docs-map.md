# Docs Map

Use this map as a generic structure for game projects. Always prefer the current project's actual `docs/README.md` if names or ownership differ.

## Source docs

| Path | Read when | Update when |
|---|---|---|
| `AGENTS.md` | Starting work in the repo or checking hard AI rules | Startup instructions or non-negotiable boundaries change |
| `docs/README.md` | Choosing the authoritative source for a task | The docs map, information boundaries, or generated-file policy changes |
| `docs/00_PROJECT_BRIEF.md` | Confirming scope, platform, MVP, team constraints, non-goals | Scope, target platform, release goal, MVP, or priority changes |
| `docs/01_GAME_DESIGN.md` | Implementing gameplay facts, player rules, loops, interactions | Gameplay rules, values, economy, UI rules, AI behavior, victory, or loss conditions change |
| `docs/02_BACKLOG.md` | Choosing phase, priority, blockers, or next milestone | Task status, blockers, priority, release phase, or recommended next task changes |
| `docs/03_DEV_WORKFLOW.md` | Coding, testing, Git, validation, architecture, logging | Architecture, tests, tooling, commit rules, logs, or collaboration rules change |
| `docs/04_PROJECT_STRUCTURE.md` | Locating code/assets/tests and ownership boundaries | Directory layout, ownership, ignored paths, or generated paths change |
| `docs/05_DEBUG_CONSOLE_DESIGN.md` | Adding debug console, trace, telemetry, or structured logs | Debug UI, trace schema, log sinks, or runtime diagnostics change |
| `docs/06_FEATURE_DESIGN.md` | Designing or finding feature docs | Feature index, feature-board tooling, or feature workflow changes |
| `docs/features/Fxxx-*.md` | Designing or implementing a specific feature | That feature's goal, boundary, config, flow, acceptance, tests, or next step changes |
| `docs/tasks/README.md` | Understanding task-file organization | Task files are added, renamed, merged, or retired |
| `docs/tasks/MVP_EXECUTION_ORDER.md` | Deciding the next milestone or current execution order | Milestone order, recommended next work, or phase transition changes |
| `docs/tasks/Mxx*.md` | Executing a concrete milestone | Milestone scope, prerequisites, validation commands, or done criteria change |
| `docs/tasks/logs/YYYY/MM/*.json` | Reading or writing task completion evidence | A file-changing task completes or validation state changes |

## Generated files

Treat generated files as views or indexes, not hand-edited sources:

- `docs/features/feature-index.json`
- `docs/features/FEATURES.html`
- `docs/tasks/ai-change-log.json`
- `docs/tasks/AI_CHANGELOG.html`
- Any local SQLite/cache/build output

Regenerate these with project tools after changing source feature docs or task logs. If generated files and sources conflict, fix the source and rerun the generator.

## Information boundaries

- Scope and priority belong in brief/backlog, not gameplay docs.
- Gameplay facts belong in the game design source, not tasks or logs.
- Architecture, tests, Git, and validation belong in the workflow doc.
- Feature docs describe what, why, experience, boundaries, config, and acceptance.
- Task docs describe when, prerequisites, order, validation, commit points, and logs.
- Task logs record what actually changed and how it was verified.
