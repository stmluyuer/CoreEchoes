# Task Log Lifecycle

## States

- Draft: created from current evidence, may contain explicit assumptions or missing validation notes.
- Recorded: source JSON exists in the project log directory and follows the expected naming/date convention.
- Validated: schema/tool validation passes, or failures are recorded with clear remediation.
- Refreshed generated artifacts: AI changelog JSON/HTML or other derived files are regenerated.
- Committed: source log, generated artifacts, and related work are included in a local commit when requested or required by project rules.
- Archived/Historical: old source logs remain immutable except for corrections allowed by project policy.

## One log or many

Follow the project convention. Common patterns:

- One task slice gets one source log.
- A long milestone may have multiple logs, one per independently validated slice.
- A same-slice amendment updates the original log and notes the amendment.
- A rollback, hotfix, or separate bug fix gets a new log.

## Cross-day and cross-milestone work

- Cross-day work: use the completion or recording date unless project rules say otherwise; mention earlier work in summary or reason.
- Cross-milestone work: record each meaningful slice under the relevant task reference, or create one log only if the file scope and validation are inseparable.
- Docs-only work: still record when project workflow, architecture, task status, feature specs, or rules changed.
- Small fixes: keep the log concise but include cause, scope, validation, generated artifacts, and risks.

## Update versus add

- Same task and same slice, only adding validation or correcting omissions: update existing log.
- Same task but new objective, new file range, or new validation surface: add a new log.
- Fixing an omission from the original task: update original log and mention amendment when schema allows.
- Rollback or hotfix: add a separate log.
