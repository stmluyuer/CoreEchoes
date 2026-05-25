# Feature Doc Template

Copy this into `docs/features/Fxxx-kebab-case-title.md` and adapt metadata keys/values to the current project.

````md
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
- Feature index: `docs/06_FEATURE_DESIGN.md`
- Related features: `docs/features/Fxxx-...md`
- Related task or milestone docs: `docs/tasks/...`

## Summary

Describe the feature in 2 to 4 sentences. Include the player/user value and the main architectural constraint.

## Goals

- Goal 1.
- Goal 2.
- Goal 3.

## Non-goals

- Out-of-scope item 1.
- Out-of-scope item 2.
- Do not let Control UI, presentation scripts, network adapters/RPC handlers, or clients decide authority outcomes.

## Player / User Flow

```text
Entry point -> Player/user action -> Feedback -> Result -> Follow-up state
```

1. Step one.
2. Step two.
3. Step three.

## Rules and Behaviors

- Rule or behavior 1.
- Rule or behavior 2.
- Failure or cancellation behavior.
- If a rule already exists in the game design authority source, link it instead of copying the full rule.

## Affected Layers

| Layer | Affected? | Responsibility |
|---|---|---|
| Core / Domain / Rules | Yes/No | Pure rules and deterministic outcomes. |
| Authority Runtime / Server / Host | Yes/No | Owns authoritative execution and validates requests. |
| Network / Replication / Adapter | Yes/No | Translates inputs, RPC/messages, state snapshots, events, and replication. |
| Engine Integration | Yes/No | Godot scene objects, `SceneTree` lifecycle, assets/resources, physics snapshots, `InputMap`, Autoload wiring. |
| Presentation / View / Animation / Audio | Yes/No | Displays state and feedback without deciding outcomes. |
| UI / HUD / Menu | Yes/No | Uses `Control`/`CanvasLayer` to collect user intent and display state/errors. |
| Tools / Debug / Editor | Yes/No | Authoring, debug, commands, export checks, editor/plugin validation helpers. |
| Persistence / Save / Config | Yes/No | Stores configuration, durable state, or authored `Resource`/data files. |
| Tests | Yes/No | Automated and manual coverage. |

## Authority Risk

Risk level: None / Low / Medium / High

Reason:

- What outcome can change?
- Is the feature multiplayer-visible?
- Can a client/user forge or duplicate the request?
- Which layer decides the result?

High-risk requirements:

- Authoritative decision layer:
- Allowed client/player requests:
- Forbidden result decisions in Control UI/view/Node scripts/network/presentation:
- Core rule tests needed before implementation:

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
| ExampleField | 1 | 0-4 | Config | Replace with real fields or remove. |

Config flow:

```text
Control UI or authoring input -> launch/config data -> authority/runtime translation -> Core/domain input
```

## UI / UX

- Entry points and controls:
- Visible states:
- Error states:
- Accessibility or layout constraints:
- Manual validation viewports or devices:

## Network / Sync

- Requests sent by client/player:
- Godot mechanism: RPC / MultiplayerAPI / MultiplayerSpawner / MultiplayerSynchronizer / custom snapshots / single-player only:
- State snapshots replicated:
- Events/messages emitted:
- Idempotency or duplicate-submission handling:
- Host/server rejection behavior:

## Edge Cases

- Empty or invalid input:
- Boundary values:
- Concurrent actions:
- Late join / reconnect / scene reload:
- Cancel, timeout, death, disconnect, or rollback:

## Acceptance Criteria

- Given [initial condition], when [action], then [observable result/state].
- Given [invalid or edge condition], when [action], then [rejection or fallback].
- Given [multiplayer/client condition], when [request], then [authority decision and sync result].

## Test Plan

- Core/domain rules tests:
- Config/data validation:
- Godot scene/runtime smoke checks:
- Network host-client or multiplayer peer smoke checks:
- UI interaction smoke checks:
- Manual playtest checklist:
- Regression risks:

## Implementation Notes

- Likely files or systems to inspect:
- Suggested implementation slices:
- Compatibility constraints:
- Migration or data concerns:

## Open Questions

- [ ] Question 1.
- [ ] Question 2.

## Next Tasks / Handoff

Paste or link the implementation handoff prompt here when ready.

```text
Use the feature doc at docs/features/Fxxx-kebab-case-title.md. Implement only the first verifiable slice...
```
````
