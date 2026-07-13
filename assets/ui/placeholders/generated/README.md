# AI 生成占位图

本目录存放《地心回响》在 O17 导出/提交前用于增强主题辨识度的 AI 生成占位图。它们是临时美术资源，用于截图、冒烟体验和后续 UI 接入验证，不代表最终美术品质。

## 使用原则

- 文件命名使用 `snake_case`，当前保留的运行时结构资源放入 `effects/` 和 `ui/`；`layouts/`、`promo/` 与 `raw/` 只作生产参考。
- `raw/` 保留生成器原始输出或资产表原图，方便后续重新裁切、抠图或替换。
- 非 `raw/` 目录只保留结构性 UI、特效和生产参考图片；背景、角色、敌人、事件、结局、P 键与标题已改为代码绘制或文本。
- 这些资源没有接入规则层，不改变生命、热值、P 键、印记、Boss 或结局规则。

## 当前资产

### 特效

- `effects/heart_mark_ember_effect.png`：玩家印记余烬效果透明占位原尺寸。
- `effects/heart_mark_ember_effect_256.png`：玩家印记余烬效果 256 画布版本。
- `effects/heart_mark_ember_effect_128.png`：玩家印记余烬效果 128 画布版本。

### UI 基础件

- `ui/card_frame_normal.png`：普通卡牌框。
- `ui/card_frame_dark.png`：暗黑卡牌框。
- `ui/card_frame_echo.png`：回响卡牌框透明占位原尺寸。
- `ui/card_frame_echo_300x420.png`：回响卡牌框 300x420 版本。
- `ui/card_back.png`：卡牌背面。
- `ui/bar_heat.png`：热值条占位。
- `ui/bar_health.png`：生命条占位。
- `ui/bar_shield.png`：护盾条占位。
- `ui/icon_action_point.png`：行动点图标。
- `ui/icon_heart_mark.png`：地心印记图标。
- `ui/icon_restraint_echo.png`：克制回响图标透明占位原尺寸。
- `ui/icon_restraint_echo_128.png`：克制回响图标 128 画布版本。
- `ui/icon_restraint_echo_64.png`：克制回响图标 64 画布版本。
- `ui/icon_frozen.png`：冻结状态图标。
- `ui/ui_asset_sheet.png`：UI 基础件整表，主要用于预览或重新裁切。

### 布局、遮罩与宣传

- `layouts/battle_hud_layout_sketch.png`：战斗主界面布局草图。
- `promo/promo_key_art.png`：宣传主视觉占位。
- `promo/screenshot_frame.png`：宣传截图遮罩 / 边框透明 PNG。

## 后续接入建议

1. Battle HUD 只继续加载热值条、生命/护盾条、行动点、意图、卡框等结构性 UI；插画槽由 `CodeDrawnPresentationPlaceholder` 绘制。
2. 主菜单标题使用文本，主菜单/战斗背景、敌人、事件、结局、P 键和触碰闪光均不再依赖图片。
3. 区域、事件或终局切换后，需要人工检查 1280x720、1600x900、1920x1080 下代码占位不遮挡 UI。

## 已知限制

- UI 基础件是从整表裁切出来的占位，不保证九宫格拉伸边界适合最终 UI。
- 代码绘制占位只保证信息区分和布局稳定，不代表未来正式插画方向。
