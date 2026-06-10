# game

本目录是后续正式玩法内容和当前通用 runtime 入口。

当前已有：

- `runtime/`：场景路由和游戏占位场景控制器。
- `input/`：通用 InputMap 常量和输入 Debug 适配。
- `config/`：用户偏好配置契约和 `user://settings.json` 读写入口。
- `localization/`：UI 本地化 key 和 `TranslationServer` 接入。

Game Jam 题目和核心玩法尚未确定，因此暂不拆分 `player/`、`enemies/`、`items/`、`levels/` 或 `systems/` 等子目录。等玩法闭环明确后，再按 `docs/04_PROJECT_STRUCTURE.md` 的 C# 进阶版逐步创建。
