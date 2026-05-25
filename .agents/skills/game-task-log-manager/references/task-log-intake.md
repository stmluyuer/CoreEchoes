# Task Log Intake

## Minimal collection checklist

Ask as little as possible. If `git diff`, project docs, and command output answer a question, draft the log directly and list assumptions.

### What changed?

- Changed files and actions from `git status` and `git diff`.
- Behavioral change, docs change, tool change, asset/config change, scene/resource change, or test-only change.

### Why changed?

- User request, bug, task spec, feature spec, failing test, workflow cleanup, or validation result.

### Which task, feature, or milestone?

- Task id, milestone doc, issue, feature doc, or "untracked small fix" when no formal task exists.

### Which layers are affected?

- Core/Domain/Rules.
- Godot Runtime/Autoload/SceneTree.
- Multiplayer/Replication/Adapter.
- Godot Scene/Node/Resource Integration.
- Presentation/View/Animation/Audio.
- UI/HUD/Menu.
- Tools/Debug/Editor.
- Persistence/Save/Config.
- Docs.
- Tests.

### Authority impact?

- None: docs, display-only UI, non-authoritative visuals, tooling notes.
- Low: state reading, display configuration, non-adjudicating interactions.
- Medium: input requests, multiplayer sync, state mapping, prediction, host/client interaction, Autoload service coordination.
- High: damage, resources, win/loss, death, spawning, trading, economy, drops, AI decisions, turn/tick advancement, saves.

For Medium or High, record who decides results, what clients may request, whether Core/domain tests changed, and whether Godot `Node`, `Control`, `SceneTree`, `Resource`, Autoload, UI, or presenter code avoids deciding core outcomes.

### Tests or validation run?

- Exact command, working directory if not project root, result, important output summary.
- If not run, the specific reason.

### Manual verification?

- What was checked, where, by whom if known, and result. If it still needs manual play, say so.

### Generated artifacts refreshed?

- Generator command and derived file list, or reason not run.

### Commit or handoff needed?

- Commit only when explicitly requested. Prepare a summary otherwise.

## User input mapping examples

- "Record this small fix" maps to a small-fix log based on current diff, narrow validation, generated artifacts, and assumptions.
- "UI layout changed, tests did not run because the Godot editor was busy" maps to UI/Presentation affected layer, authority impact None/Low, validation `Not run` with editor-session reason, and manual verification follow-up.
- "Client can now send an attack request" maps to Multiplayer/Adapter and Godot Runtime layers, Medium authority impact, client may request intent only, Host/Core decides results, and multiplayer smoke or not-run reason.
- "Fixed Core damage rules" maps to Core/Domain/Rules, High authority impact, Core tests required or a clear not-run reason.
