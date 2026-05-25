# Feature Design Workflow

Write feature design before implementation when adding or materially changing a user-facing feature, system, or cross-layer behavior.

## Features versus tasks

- Feature docs: what, why, experience, boundaries, config/data, acceptance, tests, next steps.
- Task docs: when, prerequisites, order, validation commands, commit points, task logs.
- Gameplay rules: stay in the project's rules source; feature docs reference them instead of copying them.

## Workflow

1. Read `docs/README.md` and `docs/06_FEATURE_DESIGN.md`.
2. Check if an existing `docs/features/Fxxx-*.md` owns the feature.
3. For new features, choose the next ID according to the project's convention.
4. Fill in authority risk and affected layers before implementation.
5. Define the smallest verifiable slice.
6. Refresh generated feature board/index if project tooling exists.
7. If the feature changes milestone order or phase goals, update backlog/tasks separately.

## Feature template

```md
---
id: Fxxx
title: Feature name
status: Idea
priority: P1
layers: [Core, Authority, Network, Godot, Scene, UI, Presentation, Docs, Tools, Tests]
authorityRisk: Medium
next: Define the first verifiable slice
summary: One sentence describing the problem solved and the boundary.
---

# Fxxx Feature name

## Goal

Describe the player, design, production, or architecture problem this feature solves.

## Non-goals

- Explicitly exclude scope that should not be implemented now.
- State any authority decisions the client/UI must not make.

## Player Flow

```text
Entry -> Input -> Feedback -> Authoritative result -> Follow-up
```

## Affected Layers

- Core / Domain / Rules:
- Authority Runtime / Host / Server / Local Simulation:
- Network / Adapter:
- Godot / Scene:
- UI / Presentation:
- Tools / Docs / Tests:

## Authority Risk

Classify as Low, Medium, or High and explain why.

- Low: docs or presentation only; no adjudication.
- Medium: input, display, config, or sync data changes, but no direct outcome rules.
- High: rules, permissions, tick order, authority, victory, death, economy, combat, inventory, save, or cross-layer behavior.

## Layer Boundaries

State who can request, who can adjudicate, who synchronizes, and who presents.

## Data / Config

| Field | Default | Range | Owner | Notes |
|---|---:|---:|---|---|
| ExampleValue | 1 | 0-4 | Core | Replace with project data |

## Acceptance Criteria

- Criteria are observable and testable.
- Core boundary remains intact.
- Client/UI does not adjudicate authoritative results.
- Validation commands and manual checks are recorded.

## Tests

- Core/unit:
- Integration:
- Godot/editor:
- Network smoke:
- Manual playtest:

## Next Steps

- First verifiable slice.
- Follow-up task or milestone, if needed.
```

## Review checklist

- Does this doc avoid copying the full game design?
- Are authority risk and affected layers explicit?
- Is there at least one small acceptance criterion that can be verified now?
- Does every cross-layer behavior say which layer owns the decision?
- Does the feature require backlog/task updates, or is the feature doc enough?
