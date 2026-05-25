# AI Changelog Workflow

## Source of truth

AI changelog JSON/HTML should be generated from task logs or another documented source. Do not treat the AI changelog as the only source record when source task logs exist.

## Human-facing entry qualities

Generated or summarized entries should preserve:

- Concise title.
- Short summary.
- Task, milestone, issue, or feature reference.
- Date.
- Affected systems or layers.
- Validation evidence.
- Risk or follow-up.
- Source log path or id where supported.

## Review after generation

After refreshing changelog artifacts, verify:

- The latest entry exists.
- Date and timezone are correct.
- Task id, source path, links, or references are correct.
- Text is readable and has no encoding corruption.
- There is no huge unrelated diff.
- Generated entry count matches source logs when the tool exposes counts.

If the project has no AI changelog tool, provide a suggested command or checklist instead of inventing a generator.
