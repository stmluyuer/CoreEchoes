# Authority Boundaries

Use project-specific names, but keep authority decisions in the rule-owning layer.

## Generic layers

| Layer | Owns | Must not own |
|---|---|---|
| Core / Domain / Rules | Deterministic gameplay rules, validation, state transitions, outcome calculation | Godot nodes, scenes, UI, network transport, animation, audio |
| Authority Runtime / Host / Server / Local Simulation | Tick orchestration, command collection, world snapshots, calls into Core, publishes authoritative state/events | Presentation-only feedback or client-only guesses as truth |
| Network / Adapter | Maps input commands, state snapshots, and events between runtime and transport | Damage formulas, victory checks, economy, inventory outcomes, deaths, saves |
| Godot Scene / Node | Physics queries, spawning visuals, Godot lifecycle, scene/PackedScene wiring | Final gameplay adjudication unless explicitly delegated to Core or authority runtime |
| Presentation / UI / View | Input collection, HUD, animation, audio, VFX, camera, feedback | Authoritative health, resources, item effects, score, victory, death, save data |

## Allowed

- Client/UI sends "I want to attack", "I want to collect", "I want to use item".
- Authority runtime validates command timing, ownership, range, cooldown, and permissions.
- Core computes outcomes from explicit inputs and snapshots.
- Network adapter serializes commands, snapshots, and events.
- Presentation renders the authoritative state and may predict visuals if the project allows reconciliation.

## Forbidden

- Client/UI sends "I hit", "I collected", "I dealt 10 damage", "I won".
- View, controller, Control node, scene script, autoload, MultiplayerSynchronizer, or PackedScene mutates authoritative resources, health, inventory, death, score, economy, or save result.
- Adapter duplicates rule formulas because it is "convenient".
- Generated UI state becomes the source of truth for gameplay state.
- Tests assert only visuals for a Core rule that should be deterministic.

## Move up to Core or authority runtime when

- A decision must be cheat-resistant, replayable, saved, synchronized, or balanced.
- Multiple clients must agree on the result.
- A future bot, replay, offline sim, server, or deterministic test needs the same rule.
- The behavior affects economy, progression, combat, death, victory, inventory, status, cooldowns, or permissions.

## Godot example

This is the default mapping for Godot projects:

```text
Player or client can request, local authority/host/server adjudicates, Core owns rules, Godot multiplayer/adapters synchronize, scenes and UI present.
```

Typical mapping:

- `_input`, `_unhandled_input`, UI signals, or command objects: collect intent, not outcomes.
- Host/server/local authority node: validates timing, ownership, range, cooldowns, and permissions before calling Core.
- Core GDScript/C# rules: compute deterministic outcomes from explicit inputs and snapshots without `Node`, `SceneTree`, `PackedScene`, UI, audio, rendering, physics-server, or multiplayer API dependencies.
- Godot multiplayer, RPC, `MultiplayerSynchronizer`, or custom adapters: synchronize commands, snapshots, and events.
- `Node`, `Control`, `CanvasLayer`, `AnimationPlayer`, audio, VFX, camera, and scene scripts: adapt, synchronize, or present.

## Review checklist

- Which layer decides the outcome?
- Can a malicious or buggy client forge this result?
- Is the same rule needed by bots, tests, replays, saves, or servers?
- Is this code translating data or deciding rules?
- Does Core extend or import Godot scene, UI, network, input, audio, rendering, or physics APIs?
- Do presentation files contain words like `ApplyDamage`, `SetWinner`, `CollectAuthoritative`, `Kill`, `GrantCurrency`, or `SaveProgress`?
- Are authority exceptions documented in a feature design or workflow doc?
