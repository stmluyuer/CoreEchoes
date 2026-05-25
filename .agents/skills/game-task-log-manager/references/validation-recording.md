# Validation Recording

## Be concrete

Validation entries must be evidence, not reassurance. Record exact commands, outcomes, important output, and limitations. Do not fabricate results, manual play, screenshots, or commit hashes.

## Command record format

Use the project schema, but preserve these facts where possible:

- Command: exact command or manual verification action.
- Working directory: include if not obvious from project root.
- Result: passed, failed, blocked, not run, or partially verified.
- Relevant output summary: counts, failing test names, important warnings, generated file paths.
- Failure reason: environment, dependency, unrelated existing failure, schema error, compilation error, or user instruction.
- Follow-up: what remains to verify or fix.

## Common validation types

- Core unit tests.
- Godot editor open/import check.
- Godot scene smoke test.
- Godot headless command, such as `godot --headless --path <project>`.
- Godot GUT or GdUnit4 test run.
- Godot C# isolated test run, such as `dotnet test`, when code is separated from engine-only APIs.
- Multiplayer host/client smoke test.
- Manual playtest.
- Schema validation.
- Generated artifact refresh.
- Static boundary check or grep check.
- Formatting or whitespace checks.
- Not run, with an explicit reason.

## Valid "not run" reasons

- Environment unavailable.
- Godot binary unavailable, editor session unavailable, manual play required, or hardware unavailable in this session.
- Unrelated to docs-only change.
- User requested no test run.
- Existing project test failure unrelated to this change.
- Tool requires network or credentials not available.

Avoid `tested`, `works`, `looks fine`, and bare `N/A`. If the schema requires a short field, add detail in a note or adjacent validation item.
