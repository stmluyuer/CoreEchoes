# AI 生成占位图

本目录存放《地心回响》在 O17 导出/提交前用于增强主题辨识度的 AI 生成占位图。它们是临时美术资源，用于截图、冒烟体验和后续 UI 接入验证，不代表最终美术品质。

## 使用原则

- 文件命名使用 `snake_case`，按用途放入 `backgrounds/`、`enemies/`、`icons/`、`ui/` 和 `raw/`。
- `raw/` 保留生成器原始输出或资产表原图，方便后续重新裁切、抠图或替换。
- 非 `raw/` 目录里的 PNG 是当前建议在游戏中引用的占位版本。
- 图片内不烘入中文、英文、数值或按钮文案；这些内容继续交给 UI 文本和本地化系统。
- 这些资源没有接入规则层，不改变生命、热值、P 键、印记、Boss 或结局规则。

## 当前资产

### 背景

- `backgrounds/background_red_cavern.png`：赤热洞穴背景，用于 4-7 层或高热值战斗氛围。
- `backgrounds/background_earthcore.png`：地心核心背景，用于 Boss / 真结局试炼氛围。
- `backgrounds/background_death_choice.png`：死亡 / 触碰它界面背景。

### 敌人与 Boss

- `enemies/enemy_cave_bat.png`：矿洞蝠透明占位原尺寸。
- `enemies/enemy_cave_bat_256.png`：矿洞蝠 256 画布版本，优先用于战斗 UI。
- `enemies/boss_earthcore_shadow.png`：地心之影透明占位原尺寸。
- `enemies/boss_earthcore_shadow_512.png`：地心之影 512 画布版本，优先用于 Boss UI。

### P 键图标

- `icons/p_key_safe.png`：安全状态。
- `icons/p_key_danger.png`：危险状态。
- `icons/p_key_high_risk.png`：高危状态。
- `icons/p_key_near_death.png`：濒死状态。
- `icons/p_key_states_sheet.png`：四状态整表，主要用于预览或重新裁切。

### UI 基础件

- `ui/card_frame_normal.png`：普通卡牌框。
- `ui/card_frame_dark.png`：暗黑卡牌框。
- `ui/bar_heat.png`：热值条占位。
- `ui/bar_health.png`：生命条占位。
- `ui/bar_shield.png`：护盾条占位。
- `ui/icon_action_point.png`：行动点图标。
- `ui/icon_heart_mark.png`：地心印记图标。
- `ui/icon_frozen.png`：冻结状态图标。
- `ui/ui_asset_sheet.png`：UI 基础件整表，主要用于预览或重新裁切。

## 后续接入建议

1. 战斗 HUD 优先接入四档 P 键图标、热值条、生命/护盾条和行动点图标。
2. 普通敌人列表中用 `enemy_cave_bat_256.png` 区分热岩虫和矿洞蝠。
3. Boss 阶段用 `boss_earthcore_shadow_512.png` 替换当前复用敌人图。
4. 区域或终局切换时再接入三张背景，接入前人工检查 1280x720、1600x900、1920x1080 下 UI 不遮挡关键构图。
5. 若后续有正式美术，保持同名替换或在接入代码中集中改资源路径。

## 已知限制

- P 键濒死态和地心印记图标来自绿幕/透明化后的占位素材，已做边缘调色清理，但仍可能在缩放时出现轻微暖黄边。
- UI 基础件是从整表裁切出来的占位，不保证九宫格拉伸边界适合最终 UI。
- 当前只完成资源落盘和整理，尚未把这些图接入 Battle HUD 或场景。
