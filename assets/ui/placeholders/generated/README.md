# AI 生成占位图

本目录存放《地心回响》在 O17 导出/提交前用于增强主题辨识度的 AI 生成占位图。它们是临时美术资源，用于截图、冒烟体验和后续 UI 接入验证，不代表最终美术品质。

## 使用原则

- 文件命名使用 `snake_case`，按用途放入 `backgrounds/`、`cards/`、`characters/`、`effects/`、`endings/`、`enemies/`、`events/`、`icons/`、`layouts/`、`overlays/`、`promo/`、`ui/` 和 `raw/`。
- `raw/` 保留生成器原始输出或资产表原图，方便后续重新裁切、抠图或替换。
- 非 `raw/` 目录里的 PNG 是当前建议在游戏中引用的占位版本。
- 除 `ui/title_core_echoes.png` 这个主菜单标题字占位外，图片内不烘入中文、英文、数值或按钮文案；这些内容继续交给 UI 文本和本地化系统。
- 这些资源没有接入规则层，不改变生命、热值、P 键、印记、Boss 或结局规则。

## 当前资产

### 背景

- `backgrounds/background_red_cavern.png`：赤热洞穴背景，用于 4-7 层或高热值战斗氛围。
- `backgrounds/background_earthcore.png`：地心核心背景，用于 Boss / 真结局试炼氛围。
- `backgrounds/background_death_choice.png`：死亡 / 触碰它界面背景。
- `backgrounds/background_shallow_mine.png`：浅层矿洞背景，用于 1-3 层战斗 / 下潜氛围。
- `backgrounds/main_menu_earthcore_no_letter.png`：主菜单背景，用冷蓝矿洞和暗红地心裂隙表现“克制 / 诱惑”，不包含字母、键帽或可读文字。

### 事件与结局

- `events/event_supply_box.png`：裂开的补给箱事件图。
- `events/event_trapped_explorer.png`：被困的探险者事件图。
- `events/event_silent_altar.png`：沉默祭坛事件图。
- `endings/ending_incomplete_truth.png`：残缺真相结局图。
- `endings/ending_true_ending.png`：真结局图。
- `endings/ending_death.png`：死亡结局图。

### 敌人与 Boss

- `enemies/enemy_cave_bat.png`：矿洞蝠透明占位原尺寸。
- `enemies/enemy_cave_bat_256.png`：矿洞蝠 256 画布版本，优先用于战斗 UI。
- `enemies/enemy_heat_rock_worm_v2.png`：新版热岩虫透明占位原尺寸。
- `enemies/enemy_heat_rock_worm_v2_256.png`：新版热岩虫 256 画布版本。
- `enemies/enemy_stone_golem.png`：裂石傀儡透明占位原尺寸。
- `enemies/enemy_stone_golem_320.png`：裂石傀儡 320 画布版本。
- `enemies/enemy_ash_priest.png`：灰烬祭司透明占位原尺寸。
- `enemies/enemy_ash_priest_320.png`：灰烬祭司 320 画布版本。
- `enemies/enemy_black_ice_guard.png`：黑冰守卫透明占位原尺寸。
- `enemies/enemy_black_ice_guard_384.png`：黑冰守卫 384 画布版本。
- `enemies/boss_earthcore_shadow.png`：地心之影透明占位原尺寸。
- `enemies/boss_earthcore_shadow_512.png`：地心之影 512 画布版本，优先用于 Boss UI。
- `enemies/boss_earthcore_shadow_phase2.png`：地心之影二阶段透明占位原尺寸。
- `enemies/boss_earthcore_shadow_phase2_512.png`：地心之影二阶段 512 画布版本。

### 角色与特效

- `characters/player_explorer_silhouette.png`：玩家冒险者剪影透明占位原尺寸。
- `characters/player_explorer_silhouette_256.png`：玩家冒险者剪影 256 画布版本。
- `effects/heart_mark_ember_effect.png`：玩家印记余烬效果透明占位原尺寸。
- `effects/heart_mark_ember_effect_256.png`：玩家印记余烬效果 256 画布版本。
- `effects/heart_mark_ember_effect_128.png`：玩家印记余烬效果 128 画布版本。

### P 键图标

- `icons/p_key_safe.png`：安全状态。
- `icons/p_key_danger.png`：危险状态。
- `icons/p_key_high_risk.png`：高危状态。
- `icons/p_key_near_death.png`：濒死状态。
- `icons/p_key_states_sheet.png`：四状态整表，主要用于预览或重新裁切。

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
- `ui/title_core_echoes.png`：主菜单标题字占位。
- `ui/ui_asset_sheet.png`：UI 基础件整表，主要用于预览或重新裁切。

### 卡牌图标

- `cards/card_icons_sheet.png`：16 格卡牌图标整表。
- `cards/card_frost_slash.png`、`cards/card_shatter_ice.png`、`cards/card_frost_armor.png`、`cards/card_cold_entanglement.png`、`cards/card_cold_surge.png`、`cards/card_frozen_blood.png`、`cards/card_steady_descent.png`、`cards/card_recenter_breath.png`：8 张普通卡补充图标。
- `cards/card_heart_claw.png`、`cards/card_black_blood_return.png`、`cards/card_borrowed_cold.png`、`cards/card_echo_trade.png`：4 张暗黑卡图标。
- `cards/card_calm_echo.png`、`cards/card_guard_heart.png`、`cards/card_surface_memory.png`：3 张回响卡图标。
- `cards/card_universal_echo.png`：备用回响 / 冷色通用图标。

### 布局、遮罩与宣传

- `layouts/battle_hud_layout_sketch.png`：战斗主界面布局草图。
- `overlays/p_key_touch_flash_overlay.png`：P 键触碰瞬间红光半透明遮罩。
- `overlays/p_key_touch_flash_overlay_preview.png`：P 键红光遮罩的非透明预览图。
- `promo/promo_key_art.png`：宣传主视觉占位。
- `promo/screenshot_frame.png`：宣传截图遮罩 / 边框透明 PNG。

## 后续接入建议

1. Battle HUD 已接入四档 P 键图标、热值条、生命/护盾条、行动点图标、卡牌框、卡牌图标、区域/事件/结局背景、普通敌人、精英和 Boss / 二阶段 Boss 图。
2. 主菜单标题字和 P 键红光遮罩已接入当前 UI；玩家剪影、印记余烬和宣传素材仍是资源占位，后续按具体 UI / 演出切片接入。
3. 区域、事件或终局切换后，需要人工检查 1280x720、1600x900、1920x1080 下 UI 不遮挡关键构图。
4. 若后续有正式美术，保持同名替换或在接入代码中集中改资源路径。

## 已知限制

- P 键濒死态和地心印记图标来自绿幕/透明化后的占位素材，已做边缘调色清理，但仍可能在缩放时出现轻微暖黄边。
- UI 基础件是从整表裁切出来的占位，不保证九宫格拉伸边界适合最终 UI。
- 卡牌图标由 4x4 整表裁切，边缘可能保留少量分隔线痕迹，正式接入前建议在 64x64 和手牌尺寸下人工看一眼。
- `overlays/p_key_touch_flash_overlay.png` 是从非透明红光图转换出的半透明遮罩，使用时建议由代码再调低 alpha。
- 当前已完成 Battle HUD 的主要资源路径接入，并已接入主菜单标题字和 P 键触碰红光遮罩；玩家剪影、印记余烬和宣传素材尚未接入具体 UI / 演出。
