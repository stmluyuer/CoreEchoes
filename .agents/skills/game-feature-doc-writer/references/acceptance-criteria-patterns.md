# Acceptance Criteria Patterns

Write criteria as observable checks. Prefer Given / When / Then. Include automated tests or manual validation methods where useful.

## Core Rule Feature

- Given a valid initial state, when the rule receives a valid command, then the expected state transition and domain event are produced.
- Given an invalid command, when the rule is evaluated, then state remains unchanged and a rejection/error event is produced.
- Given a boundary value, when the rule runs, then clamping, limits, or failure behavior is deterministic.
- Given two conflicting commands in the same tick/turn, when the rule runs, then the documented ordering is applied.
- Given the rule test project runs, then no engine, network, UI, or presentation dependency is required.

## UI / HUD Feature

- Given authoritative state is available, when the HUD opens, then it displays the current value without calculating the outcome itself.
- Given state changes, when the UI receives the update, then the displayed value changes within the expected frame/update cycle.
- Given an invalid user action, when the user submits it, then the UI shows a clear local or authority-provided error and does not mutate authority state.
- Given supported screen sizes, when the UI is displayed, then text is readable and controls do not overlap.
- Given keyboard/controller navigation is supported, when the user navigates controls, then focus order reaches every interactive element.
- Given a Godot `Control` scene is instanced, when it connects signals or receives state, then it does not require brittle hard-coded node paths outside its documented parent context.

## Menu / Settings Feature

- Given default settings, when the menu opens, then defaults are shown and no match/runtime state is changed.
- Given a valid setting change, when the user saves, then the local setting persists and reloads correctly.
- Given an invalid setting value, when the user applies it, then validation prevents saving or falls back to a documented default.
- Given multiplayer launch settings, when a non-authority client views the menu, then authority-only controls are hidden, disabled, or rejected.
- Given the user cancels, when the menu closes, then unsaved values do not affect config.

## Multiplayer / Network Feature

- Given a client sends an allowed intent, when the host/server receives it, then authority validates and applies or rejects it.
- Given a client sends a forged result, when the authority receives it, then the result is ignored or rejected.
- Given authority state changes, when replication runs, then clients observe the documented state snapshot or event.
- Given the feature uses Godot multiplayer, when RPC or MultiplayerAPI messages are sent, then authority mode, transfer mode, peer target, and rejection behavior match the doc.
- Given duplicate requests, when they arrive in the same window, then only the documented outcome is applied.
- Given a late join or reconnect, when state sync completes, then the client sees the current authoritative state.
- Given host/client smoke validation runs, then startup, join, input delivery, state sync, and event relay are covered or explicitly scoped out.

## AI / Bot Feature

- Given the AI has valid perception/input data, when it chooses an action, then the decision follows documented priority or scoring.
- Given no valid target/action exists, when the AI ticks, then it idles, patrols, or fails safely as specified.
- Given AI output is produced, when authority applies it, then it is treated as an intent or command, not a client-trusted result.
- Given multiple AI actors, when decisions run, then identifiers, targets, and commands do not leak between actors.
- Given deterministic test inputs, when the AI rule runs, then the chosen action is reproducible or the randomness is seeded.

## Item / Inventory / Economy Feature

- Given an item exists and requirements are met, when the player requests use, then authority applies the documented effect and inventory change.
- Given requirements are not met, when the player requests use, then no item/economy state changes and a rejection is reported.
- Given inventory is full, when a reward is granted, then overflow behavior matches the doc.
- Given two transfers occur concurrently, when authority resolves them, then balances never become negative or duplicated.
- Given persistence is affected, when save/load runs, then inventory/economy state round-trips correctly.

## Debug / Tooling Feature

- Given the tool is run with valid inputs, when it completes, then expected source or generated files are created or unchanged.
- Given invalid inputs, when the tool runs, then it exits with a clear error and does not corrupt source files.
- Given generated outputs are stale, when the update command runs, then outputs match source docs.
- Given check mode runs, when sources and outputs are in sync, then it exits successfully without writing files.
- Given the tool is debug-only, when used in runtime, then permissions prevent non-authority or shipping misuse.
- Given a Godot editor/export check is part of the feature, when validation runs, then `.tscn`, `.tres`, import, and export-preset effects are recorded or explicitly scoped out.

## Audio / Visual Feedback Feature

- Given an authoritative event is received, when presentation handles it, then the documented sound, animation, VFX, or camera feedback plays.
- Given the same event is not received, when local state changes visually, then no authoritative result is implied.
- Given feedback is interrupted or repeated, when a new event arrives, then the transition is documented and stable.
- Given accessibility options are enabled, when feedback plays, then the alternative cue or reduced effect is used.
- Given manual playtest runs, then timing, readability, and non-overlap are recorded.
