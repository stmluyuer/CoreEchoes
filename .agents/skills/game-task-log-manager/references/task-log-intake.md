# Task Log Intake

## Minimal collection checklist

Ask as little as possible. If `git diff`, project docs, and command output answer a question, draft the log directly and list assumptions.

### What changed?

- Changed files and actions from `git status` and `git diff`.
- Behavioral change, docs change, tool change, asset/config change, or test-only change.

### Why changed?

- User request, bug, task spec, feature spec, failing test, workflow cleanup, or validation result.

### Which task, feature, or milestone?

- Task id, milestone doc, issue, feature doc, or "untracked small fix" when no formal task exists.

### Which layers are affected?

- Core/Domain/Rules.
- Authority Runtime/Server/Host.
- Network/Replication/Adapter.
- Engine Integration.
- Presentation/View/Animation/Audio.
- UI/HUD/Menu.
- Tools/Debug/Editor.
- Persistence/Save/Config.
- Docs.
- Tests.

### Authority impact?

- None: docs, display-only UI, non-authoritative visuals, tooling notes.
- Low: state reading, display configuration, non-adjudicating interactions.
- Medium: input requests, network sync, state mapping, prediction, host/client interaction.
- High: damage, resources, win/loss, death, spawning, trading, economy, drops, AI decisions, turn/tick advancement, saves.

For Medium or High, record who decides results, what clients may request, whether Core/domain tests changed, and whether UI/View/Controller/NetworkBehaviour/Widget/MonoBehaviour code avoids deciding core outcomes.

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

- "把这次小修复记一下" maps to a small-fix log based on current diff, narrow validation, generated artifacts, and assumptions.
- "UI 调了一下位置，测试没跑，因为 Unity 开着" maps to UI/Presentation affected layer, authority impact None/Low, validation `Not run` with Editor-open reason, and manual verification follow-up.
- "客户端现在能发攻击请求了" maps to Network/Adapter and Authority Runtime layers, Medium authority impact, client may request intent only, Host/Core decides results, and network smoke or not-run reason.
- "修了 Core 伤害规则" maps to Core/Domain/Rules, High authority impact, Core tests required or a clear not-run reason.
