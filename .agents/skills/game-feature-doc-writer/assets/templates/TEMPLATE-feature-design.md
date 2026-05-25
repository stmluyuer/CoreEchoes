---
id: Fxxx
title: Specific Feature Title
status: Draft
priority: P1
layers: [Core, Authority, Network, Engine, UI, Presentation, Tests]
authorityRisk: Medium
next: Resolve open questions and define the first verifiable implementation slice.
summary: One sentence describing the problem this feature solves and the main boundary it preserves.
---

# Fxxx Specific Feature Title

## Related Docs

- Game design source: `docs/...`
- Feature design index: `docs/06_FEATURE_DESIGN.md`
- Related features: `docs/features/...`

## Summary

Describe the feature in 2 to 4 sentences.

## Goals

- Goal 1.
- Goal 2.

## Non-goals

- Out-of-scope item 1.
- Out-of-scope item 2.
- Do not let Control UI, presentation scripts, network adapters/RPC handlers, or clients decide authoritative outcomes.

## Player / User Flow

```text
Entry point -> Action -> Feedback -> Result
```

## Rules and Behaviors

- Rule or behavior 1.
- Rule or behavior 2.
- Rejection, cancellation, or failure behavior.

## Affected Layers

| Layer | Affected? | Responsibility |
|---|---|---|
| Core / Domain / Rules | Yes/No | Pure rules and deterministic outcomes. |
| Authority Runtime / Server / Host | Yes/No | Authoritative execution and request validation. |
| Network / Replication / Adapter | Yes/No | Input/RPC/state/event translation and sync. |
| Engine Integration | Yes/No | Godot lifecycle, scene objects, `SceneTree`, `InputMap`, resources, Autoload wiring, input/world adapters. |
| Presentation / View / Animation / Audio | Yes/No | Feedback from authoritative state/events. |
| UI / HUD / Menu | Yes/No | `Control`/`CanvasLayer` intent collection and state display. |
| Tools / Debug / Editor | Yes/No | Authoring, debug, generation, export/editor validation. |
| Persistence / Save / Config | Yes/No | Durable settings/state, tunable data, or authored Resource/config files. |
| Tests | Yes/No | Automated and manual coverage. |

## Authority Risk

Risk level: None / Low / Medium / High

Reason:

- Which outcome can change?
- Who decides the result?
- What can clients/users request?
- Which layers must not decide the result?

## Layer Boundaries

| Layer | Owns | Must Not Own |
|---|---|---|
| Core / Domain / Rules | | |
| Authority Runtime / Server / Host | | |
| Network / Replication / Adapter | | |
| Engine Integration | | |
| Presentation / View / Animation / Audio | | |
| UI / HUD / Menu | | |
| Tests | | |

## Data / Config

| Field | Default | Range / Values | Owner | Notes |
|---|---:|---|---|---|
| ExampleField | 1 | 0-4 | Config | Replace or remove. |

## UI / UX

- Entry points and controls:
- Visible states:
- Error states:
- Layout/accessibility constraints:

## Network / Sync

- Client/player requests:
- Godot mechanism: RPC / MultiplayerAPI / MultiplayerSpawner / MultiplayerSynchronizer / custom snapshots / single-player only:
- Replicated state:
- Events/messages:
- Rejection and duplicate handling:

## Edge Cases

- Invalid input:
- Boundary values:
- Concurrent actions:
- Cancel/timeout/disconnect:

## Acceptance Criteria

- Given [initial condition], when [action], then [observable result/state].
- Given [invalid condition], when [action], then [rejection or fallback].
- Given [multiplayer condition], when [request], then [authority and sync result].

## Test Plan

- Core/domain rules:
- Config/data validation:
- Godot scene/runtime smoke:
- Network host-client or multiplayer peer smoke:
- UI interaction smoke:
- Manual playtest:
- Regression risks:

## Implementation Notes

- Likely systems to inspect:
- Suggested implementation slices:
- Compatibility constraints:

## Open Questions

- [ ] Question 1.
- [ ] Question 2.

## Next Tasks / Handoff

Use this section for a narrow implementation prompt once the feature is ready.
