# game

本目录是当前通用 runtime 入口和后续《地心回响》正式玩法接入口。

当前已有：

- `runtime/`：场景路由和游戏占位场景控制器；后续承接 `LocalGameRuntime`、战斗调度和一局流程。
- `input/`：通用 InputMap 常量和输入 Debug 适配；后续 F014 接入 P 键玩法意图。
- `config/`：用户偏好配置契约和 `user://settings.json` 读写入口。
- `localization/`：UI 本地化 key 和 `TranslationServer` 接入。
- `audio/`：`AudioManager`、总线音量应用和占位音频播放入口。

正式卡牌战斗、热值、P 键、商店、事件、敌人、Boss、结局和表现层目录尚未创建。等 F012-F018 的实现切片开始后，再按 `docs/04_PROJECT_STRUCTURE.md` 的目录演进规则逐步创建：

```text
game/combat/
game/cards/
game/run/
game/shop/
game/events/
game/enemies/
game/boss/
game/endings/
game/presentation/
```

边界：

- `game/` 中的 Godot 节点、场景和服务负责接入、调度、展示和资源加载。
- 生命值、热值、行动点、卡牌效果、奖励、地心印记、克制回响、死亡、Boss 强化和结局等规则应优先放入未来 `core/`。
- UI 和场景脚本只发送请求，不直接裁定玩法结果。
