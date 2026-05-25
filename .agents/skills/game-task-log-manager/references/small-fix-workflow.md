# Small Fix Workflow

## Fast path

1. Identify the issue and root cause.
2. Modify the smallest practical file set.
3. Run the narrowest useful validation.
4. Add or update a source task log.
5. Refresh generated artifacts.
6. Produce a short handoff.

Small fixes still record:

- Reason.
- Scope.
- Affected layers.
- Authority impact.
- Validation.
- Risks and follow-ups.

If a small fix has no code change, such as a typo in workflow docs, follow the project rule. Default to logging docs changes when the project records workflow, task, feature, or rules docs.

## Keep the scope tight

Do not build large test infrastructure or refactor unrelated systems just to close a small fix. If missing infrastructure blocks validation, record that gap and propose a separate follow-up.
