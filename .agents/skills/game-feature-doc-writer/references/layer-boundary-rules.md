# Layer Boundary Rules

Use project-specific names when available. This reference provides a generic mapping for game projects.

## Generic Layers

| Layer | Allowed | Not Allowed |
|---|---|---|
| Core / Domain / Rules | Deterministic rules, state transitions, validation, formulas, win/loss, inventory/economy decisions, AI decision rules when pure. | Godot engine APIs, networking APIs, UI, `NodePath`, `Node`, `.tscn`, `PackedScene`, engine-specific `Resource` references, animation, audio, direct persistence writes. |
| Authority Runtime / Server / Host | Collect input intents, validate authority, call Core, own authoritative tick, manage authoritative actors, reject invalid requests. | Visual-only decisions, client-only assumptions, duplicated rule formulas outside Core. |
| Network / Replication / Adapter | Translate client requests, state snapshots, events, RPC/messages, peer IDs, transfer modes, replication, and object lifecycle. | Damage, collection, victory, economy, item effects, death, spawning rewards, saved results. |
| Engine Integration | Godot lifecycle, scene objects, `SceneTree`, physics/world snapshots, `InputMap` capture, asset/resource loading, Autoload registration, runtime wiring. | Final authority decisions that should come from Core/authority runtime. |
| Presentation / View / Animation / Audio | Render state, interpolate, animate, play sound/VFX, display reactions, local-only visual smoothing. | Decide hits, resources, death, victory, economy, inventory results, durable state. |
| UI / HUD / Menu | Use `Control`, `CanvasLayer`, menus, and HUDs to collect intent, display state/errors, local preferences, navigation, and accessibility. | Directly grant resources, decide outcomes, mutate authoritative state, bypass authority runtime. |
| Tools / Debug / Editor | EditorPlugin work, authoring, import/export validation, debug commands, local generators. | Shipping-only authority shortcuts without permission checks. |
| Persistence / Save / Config | Store settings, save state, load data, validate schema, and describe `.tres`/`.res`/JSON/config ownership when used. | Decide runtime outcomes without Core/authority validation. |
| Tests | Verify rules, adapters, UI, networking, config, regressions. | Replace production rules or become the only source of behavior. |

## Layer Boundaries Table Template

```md
| Layer | Owns | Must Not Own |
|---|---|---|
| Core / Domain / Rules | Rule inputs, deterministic outcome, domain events. | Engine, network, UI, presentation. |
| Authority Runtime / Server / Host | Request validation, authoritative tick, applying Core results. | Client-trusted outcomes. |
| Network / Replication / Adapter | Request/state/event translation, RPC, MultiplayerAPI, and sync. | Gameplay adjudication. |
| Engine Integration | Godot scene lifecycle, input/world adapters, Autoload wiring, and resource loading. | Rule outcomes. |
| Presentation / View / Animation / Audio | Visual/audio feedback from state/events. | Authoritative state changes. |
| UI / HUD / Menu | Intent collection and state display. | Outcome decisions. |
| Tests | Coverage for rules, boundaries, and smoke checks. | Unverified assertions or empty placeholders. |
```

## Signals A Rule Should Move Up To Core

- The behavior affects health, damage, resources, inventory, economy, win/loss, death, spawning, AI choice, cooldowns, turns, score, or saved state.
- The behavior must be identical in offline and online modes.
- A client could benefit by forging or replaying the result.
- Multiple presentation paths need the same decision.
- The feature requires deterministic tests before UI or network work.
- A UI or view needs to know "what happened" rather than decide it.

## Godot Boundary Notes

- Scene scripts may coordinate Godot lifecycle, input, physics queries, and node wiring, but should call into Core or authority runtime for decisions.
- `Control` UI should emit user intent and render state; it should not compute rewards, damage, inventory results, or save-authoritative outcomes.
- Autoloads are useful for globally loaded services, scene switching, or shared runtime state, but should not become an unreviewed place for all rules.
- Signals and groups are good for decoupling nodes and discovery. If a signal changes authoritative state, the receiving authority layer still owns validation.
- `Resource` files can hold authored data or config. If values affect rules, docs should state validation, defaults, and who converts them into Core inputs.
- Multiplayer docs should name whether the feature uses RPC, `MultiplayerAPI`, `MultiplayerSpawner`, `MultiplayerSynchronizer`, custom snapshots, or is explicitly single-player only.

## What Presentation Can Do

Presentation may:

- Show predicted or pending feedback clearly marked as local.
- Smooth movement or animation.
- Play audio/VFX based on authoritative events.
- Display UI errors returned by authority.
- Cache visual state for layout, interpolation, and accessibility.

Presentation must not:

- Decide whether an attack hit.
- Decide whether a resource was collected.
- Decide whether an item effect succeeded.
- Decide death, win/loss, reward, trade, economy, or save results.
- Mutate authoritative state directly.
