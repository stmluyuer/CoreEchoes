# Log Review Checklist

Use this when reviewing an existing task log. Lead with issues and cite the path or field name.

## Review categories

- Schema compliance: required fields, types, enum values, date pattern, filename convention.
- Missing required fields: any schema-required data absent or blank.
- Ambiguous summary: vague title/summary, no reason, no clear result.
- Missing changed files: files omitted, action missing, or notes too vague.
- Missing affected layers: no layer, overly broad layer, or layer contradicts diff.
- Missing authority impact: no statement about authoritative outcome, especially for network/Core/UI tasks.
- Weak validation evidence: vague results, missing commands, no not-run reason, or claimed manual verification without detail.
- Generated artifact mismatch: source log changed but generated JSON/HTML/index was not refreshed, or generated diff includes unrelated history.
- Commit/handoff gaps: missing commit status, missing risks, or no follow-up for blocked validation.
- Suggested patch: concrete edits to bring the log into compliance.

## Conclusions

- Valid: schema and evidence are sufficient.
- Needs schema fix: file cannot pass validator.
- Needs validation details: schema may pass but evidence is weak.
- Needs generated artifact refresh: source and generated outputs are out of sync.
- Too vague, rewrite required: cannot audit what changed or how it was verified.
