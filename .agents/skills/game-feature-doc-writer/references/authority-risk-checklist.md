# Authority Risk Checklist

Every feature doc must classify authority risk. Use current project labels if they differ, but keep the meaning clear.

## Risk Levels

| Risk | Meaning |
|---|---|
| None | Pure documentation, static text, local-only mockup, or non-runtime note. |
| Low | Presentation, menu, HUD, or read-only config/state display that does not decide outcomes. |
| Medium | Affects input requests, state sync, prediction, rollback, multiplayer visibility, settings that feed rules, or user flows around authority. |
| High | Changes authoritative outcomes such as damage, resources, victory, death, spawning, trading, economy, inventory, save data, drops, AI decisions, turns, or match progression. |

## Judgment Questions

- Does this feature change resources, damage, health, victory, death, spawning, economy, AI decisions, inventory, drops, turns, match phase, or save data?
- Is the outcome visible to or shared with multiple players?
- Could a client or player forge, replay, duplicate, or race the request?
- Does it require server/host/authority adjudication?
- Does it need idempotency, duplicate-submission protection, prediction, rollback, replay, or deterministic ordering?
- Does a Control UI, HUD, view/presentation script, Node scene script, Autoload, RPC handler, MultiplayerSynchronizer/MultiplayerSpawner setup, or engine component currently appear to decide a result?
- Does the feature need pure Core/domain tests before adapter, UI, or presentation work?

## High-Risk Required Fields

High-risk feature docs must explicitly include:

- Authoritative decision layer.
- Allowed client/player request shape.
- Rejected or invalid request behavior.
- Results forbidden in UI/view/controller/network/presentation.
- Core/domain rules and tests needed before integration.
- Network sync/event expectations if multiplayer-visible.
- Godot authority/sync mechanism if multiplayer-visible: RPC, `MultiplayerAPI`, `MultiplayerSynchronizer`, `MultiplayerSpawner`, or custom snapshots/events.
- Duplicate, concurrency, timeout, disconnect, death, or rollback behavior if relevant.

## Generic Examples

Low:

- A settings menu saves local brightness and volume.
- A HUD displays a server-provided health value.
- A view plays an animation when an authoritative event arrives.
- A Control scene displays read-only runtime state.

Medium:

- A client sends an interaction intent that the host must validate.
- A HUD adds predicted cooldown display but reconciles to authority state.
- A settings value changes match launch config consumed by authority.
- An Autoload routes scene transitions or launch config that later feed authority runtime.

High:

- An item grants resources or applies a combat effect.
- An AI chooses targets that affect damage or objectives.
- A save/load feature restores inventory or progression.
- A trading system transfers currency between players.
- A spawn system creates enemies, rewards, or objectives.
