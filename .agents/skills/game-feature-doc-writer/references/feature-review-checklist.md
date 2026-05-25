# Feature Review Checklist

Use this to review existing `docs/features/Fxxx-*.md` files.

## Output Shape

Lead with findings. Use file/section references when possible.

```md
## Findings

### Missing required sections
- ...

### Ambiguous rules
- ...

### Authority risks
- ...

### Layer boundary problems
- ...

### Acceptance criteria quality
- ...

### Test plan gaps
- ...

### Scope creep / hidden implementation
- ...

## Suggested patch

...

## Conclusion

Ready for implementation / Needs clarification / Needs architecture review / Too broad, split required
```

## Required Sections

Check for:

- Feature ID and specific title.
- Status and priority.
- Related/source docs.
- Affected layers.
- Authority risk.
- Goal and non-goals.
- Player/user flow.
- Rules and behaviors.
- Layer boundaries.
- Data/config.
- UI/UX.
- Network/sync.
- Edge cases.
- Acceptance criteria.
- Test plan.
- Implementation notes.
- Open questions.
- Handoff or next task.

## Ambiguous Rules

Flag when:

- The doc says "should work" without defining observable state.
- It introduces gameplay facts not present in the game design authority source.
- It mixes examples with requirements.
- It uses vague words like balanced, good, reasonable, seamless, or later without measurable conditions.
- It does not state failure/cancel/rejection behavior.

## Authority Risks

Flag when:

- Risk level is missing or too low.
- The feature changes authoritative outcomes but does not name the deciding layer.
- A client, Control UI, view/presentation script, Node scene script, Autoload, RPC handler, MultiplayerSynchronizer/MultiplayerSpawner setup, or network adapter appears to decide a result.
- Rejection, duplicate submission, or multiplayer sync behavior is omitted.
- Core/domain tests are missing for high-risk rules.

## Layer Boundary Problems

Flag when:

- Core/domain depends on Godot engine APIs, Node paths, scene files, network, or UI.
- Network/adapters contain rule formulas or outcome decisions.
- Presentation or UI mutates authoritative state.
- Offline and online paths duplicate rules.
- Persistence restores state without authority validation.

## Acceptance Criteria Quality

Good criteria:

- Use Given / When / Then or equivalent concrete checks.
- Include state changes and player-observable results.
- Cover failure/edge cases.
- Name authority and sync expectations for multiplayer.
- Mention validation method when useful.

Weak criteria:

- "Feature works."
- "UI looks good."
- "Logic is reasonable."
- "Tune later."
- "All tests pass" without saying what behavior is covered.

## Test Plan Gaps

Check whether affected layers imply:

- Core/domain unit tests.
- Config/data validation.
- Godot scene/runtime smoke checks.
- Network host-client or multiplayer peer smoke checks.
- UI interaction smoke checks.
- Persistence round-trip tests.
- Manual playtest checklist.
- Boundary dependency checks.

## Scope Creep / Hidden Implementation

Flag when:

- A feature doc tries to define multiple large systems at once.
- It includes a long class-by-class implementation plan before behavior is clear.
- It changes task order or backlog scope without updating the appropriate authority doc.
- It copies full game design rules instead of referencing the source.

## Conclusions

| Conclusion | Use When |
|---|---|
| Ready for implementation | Scope, authority, boundaries, acceptance, and tests are clear enough for a first slice. |
| Needs clarification | Open questions block behavior or acceptance. |
| Needs architecture review | Authority or layer ownership is risky or contradictory. |
| Too broad, split required | The doc combines unrelated features or cannot be implemented in small verifiable slices. |
