# Feature Doc Standard

## Purpose

A game feature doc describes what to build, why it matters, how players or users experience it, which layers it affects, who has authority, and how completion will be verified. It should reduce ambiguity before implementation so later agents or developers do not expand scope or violate architecture boundaries.

A feature doc is not:

- A task schedule.
- A full copy of the game design document.
- A backlog priority database.
- A long implementation checklist.
- A substitute for tests.

## Boundaries With Other Docs

- Game design docs are the source for gameplay facts, rules, values, roles, items, maps, win conditions, and player-facing systems.
- `project.godot`, root README files, and project structure docs are the source for Godot version, main scene, rendering/physics settings, directory layout, and local validation expectations.
- Feature design entry docs, often `docs/06_FEATURE_DESIGN.md`, explain the feature-doc system, index workflow, metadata values, and local maintenance rules.
- `docs/features/Fxxx-*.md` files describe individual feature designs.
- Task and milestone docs describe execution order, prerequisites, validation commands, task logs, and closure requirements.
- Backlog docs describe phases, priority, blockers, and scheduling context.
- Implementation prompts translate a ready feature doc into small verifiable coding slices; they are not the feature source of truth.
- Generated indexes such as `feature-index.json`, `FEATURES.html`, or equivalent boards are outputs. Do not hand-edit them unless project docs explicitly say to.

When a feature doc conflicts with the game design authority source, do not silently rewrite the rule. Point out the conflict and recommend updating the authoritative source first.

## Lifecycle

Adapt names to the current project convention. A reusable lifecycle:

| Status | Meaning |
|---|---|
| Idea | Raw concept exists, major decisions are open. |
| Draft | A best-effort feature doc exists with assumptions and open questions. |
| Proposed | Scope and boundaries are mostly clear, pending review. |
| Ready | Goal, non-goals, affected layers, authority risk, acceptance criteria, and test plan are clear enough to implement in slices. |
| In Progress | Implementation has started. |
| Implemented | Feature is built and validated according to the doc or documented deviations. |
| Deprecated | Feature is no longer planned or has been replaced. |

If the project already uses status values such as `想法`, `已设计`, `实现中`, `已实现`, or `暂缓`, keep those values and map them mentally to the lifecycle above.

## Minimum Readiness Before Implementation

A feature should not be marked ready for implementation until it clearly states:

- Goal: the player, user, design, or architecture problem being solved.
- Non-goals: what is intentionally excluded.
- Affected layers: the parts of the architecture touched by the feature.
- Authority risk: None, Low, Medium, or High, using local labels if needed.
- Layer boundaries: who decides, who translates, who displays, and what is forbidden.
- Acceptance criteria: concrete, observable, and testable.
- Test plan: automated and/or manual checks appropriate to affected layers.
- Open questions: either empty, explicitly deferred, or non-blocking.

## Drafting Rule

If the user gives an incomplete idea, write a Draft anyway. Record assumptions inline and put unresolved decisions in Open Questions. Do not block on perfect input unless the missing answer would make the feature unsafe to specify.
