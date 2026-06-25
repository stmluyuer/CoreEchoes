# 音效与 BGM 需求分配

本表用于 1 位音效负责人的音频制作分工。负责人当前使用 `音效A` 占位。

## 音频方向

- 冰系：清脆、冷风、冰裂。
- 地心/暗黑：低频、心跳、岩浆、压迫。
- 克制/真结局：更清澈、更空旷。
- UI：短、清楚、不抢戏。

## 生成状态

已按本表生成一套本地程序化占位 WAV，生成器为 `scripts/generate_audio_tasks.py`，清单为 `assets/audio/generated_audio_manifest.json`。当前文件用于 Game Jam 阶段补齐播放资源和验证链路；正式音效或 BGM 后续可在同目录替换，并同步 manifest 或资源映射。

当前应用状态：AUD-001 到 AUD-037 已注册到 `AudioManager`，主菜单使用新主菜单 BGM 和 UI 音效；战斗 HUD 已按现有 Core / Runtime 事件接入普通战斗、Boss、试炼、结局、出牌、护盾、热值、P 键、商店、事件、奖励等可识别触发点。尚未出现的细分演出会先保留为可请求资源，后续事件更细时再补触发。

2026-06-25 正式音频应用状态：已将 `assetstemp/www` 中可确定编号或语义的正式音频替换到现有运行时资源路径，包括 AUD-002 普通战斗 BGM、AUD-008 到 AUD-015、AUD-017 到 AUD-025、AUD-027 到 AUD-028、AUD-031 到 AUD-035。`aud019.mp3`、`aud020、.mp3` 和 `aud022.mp3` 已转为 WAV 后接入；`普通战斗bgm.wav` 已同步为 `combat_cavern_loop.wav` 源文件并转为 `combat_cavern_loop.ogg` 运行时版本。`aud022(常速).mp3`、`aud03.wav`、`DesignedGunshot_Pistol1_Reverb.wav`、`DesignedPunch1.wav` 和 `punch_2.wav` 已按 snake_case 文件名归档到 `assets/audio/sfx/formal_candidates/`，等待确认用途后再绑定运行时事件；`35.wav` 与 `aud035.wav` 完全相同，`心跳，常态速度.mp3` 与 `aud022(常速).mp3` 完全相同，`EM_ICE_CAST_SPELL_SOFT_01 (1).wav` 与 `aud012.wav` 完全相同，因此不重复入库。

## 需求表

| 编号 | 音效/BGM | 优先级 | 状态 | 负责人 | 使用位置 | 备注 |
|---|---|---|---|---|---|---|
| AUD-001 | 主菜单 BGM | P1 | 已生成占位 | 音效A | 主菜单 | `assets/audio/music/main_menu_theme.wav` |
| AUD-002 | 普通战斗 BGM | P0 | 已生成占位 | 音效A | 浅层矿洞、赤热洞穴战斗 | `assets/audio/music/combat_cavern_loop.wav`；72 秒循环 |
| AUD-003 | Boss 战 BGM | P0 | 已生成占位 | 音效A | 地心之影 | `assets/audio/music/boss_debt_reclaim_loop.wav`；72 秒循环 |
| AUD-004 | 真结局试炼 BGM | P1 | 已生成占位 | 音效A | 地心回响试炼 | `assets/audio/music/true_trial_echo_loop.wav` |
| AUD-005 | 结局界面 BGM | P2 | 已生成占位 | 音效A | 3 个结局 | `assets/audio/music/ending_screen_loop.wav` |
| AUD-006 | UI 确认 | P0 | 已生成占位 | 音效A | 菜单、按钮、卡牌选择 | `assets/audio/sfx/ui/ui_confirm_gem.wav`；现有测试音频保留 |
| AUD-007 | UI 取消/返回 | P0 | 已生成占位 | 音效A | 菜单、暂停、弹窗 | `assets/audio/sfx/ui/ui_cancel_stone.wav`；现有测试音频保留 |
| AUD-008 | 抽牌 | P0 | 已生成占位 | 音效A | 战斗 UI | `assets/audio/sfx/card_draw.wav` |
| AUD-009 | 出牌通用 | P0 | 已生成占位 | 音效A | 打出卡牌 | `assets/audio/sfx/card_play_generic.wav` |
| AUD-010 | 冰系攻击 | P0 | 已生成占位 | 音效A | 冰刃、霜斩、水波流、碎冰 | `assets/audio/sfx/ice_attack.wav` |
| AUD-011 | 防御/护盾 | P0 | 已生成占位 | 音效A | 冰盾、霜甲、寒气缠身 | `assets/audio/sfx/ice_shield.wav` |
| AUD-012 | 降热 | P0 | 已生成占位 | 音效A | 冰之呼吸、寒潮涌入、冻结血液 | `assets/audio/sfx/heat_down.wav` |
| AUD-013 | 抽牌/行动点增益 | P1 | 已生成占位 | 音效A | 重整呼吸、回响交易 | `assets/audio/sfx/draw_action_gain.wav` |
| AUD-014 | 冻结状态 | P0 | 已生成占位 | 音效A | 敌人获得冻结 | `assets/audio/sfx/freeze_apply.wav` |
| AUD-015 | 冻结破碎 | P1 | 已生成占位 | 音效A | 碎冰、冻结移除 | `assets/audio/sfx/freeze_shatter.wav` |
| AUD-016 | 玩家受伤 | P0 | 已生成占位 | 音效A | 战斗 | `assets/audio/sfx/player_hurt.wav` |
| AUD-017 | 敌人受伤 | P0 | 已生成占位 | 音效A | 战斗 | `assets/audio/sfx/enemy_hurt.wav` |
| AUD-018 | 敌人死亡 | P1 | 已生成占位 | 音效A | 战斗 | `assets/audio/sfx/enemy_death.wav` |
| AUD-019 | 热值上升提示 | P0 | 已生成占位 | 音效A | 回合开始、进入新层、敌人加热 | `assets/audio/sfx/heat_rise.wav` |
| AUD-020 | 热值高危警告 | P0 | 已生成占位 | 音效A | 热值 75+ | `assets/audio/sfx/heat_high_warning.wav` |
| AUD-021 | P 键低频嗡鸣 | P0 | 已生成占位 | 音效A | P 键危险状态 | `assets/audio/sfx/p_key_low_hum.wav` |
| AUD-022 | P 键心跳 | P0 | 已生成占位 | 音效A | 高危、濒死、死亡选择 | `assets/audio/sfx/p_key_heartbeat.wav` |
| AUD-023 | 触碰它瞬间 | P0 | 已生成占位 | 音效A | 战斗/商店/死亡按 P | `assets/audio/sfx/touch_it_moment.wav` |
| AUD-024 | 暗黑卡打出 | P0 | 已生成占位 | 音效A | 4 张暗黑卡 | `assets/audio/sfx/dark_card_play.wav` |
| AUD-025 | 地心印记增加 | P0 | 已生成占位 | 音效A | P 键、暗黑卡、事件 | `assets/audio/sfx/heart_mark_gain.wav` |
| AUD-026 | 克制回响获得 | P1 | 已生成占位 | 音效A | 离开商店未触碰、事件拒绝 | `assets/audio/sfx/restraint_echo_gain.wav` |
| AUD-027 | 商店打开 | P1 | 已生成占位 | 音效A | 商店界面 | `assets/audio/sfx/shop_open.wav` |
| AUD-028 | 购买/升级/删除卡牌 | P1 | 已生成占位 | 音效A | 商店 | `assets/audio/sfx/shop_purchase_upgrade.wav` |
| AUD-029 | 事件打开 | P1 | 已生成占位 | 音效A | 3 个事件 | `assets/audio/sfx/event_open.wav` |
| AUD-030 | 事件选择触碰它 | P0 | 已生成占位 | 音效A | 事件 C 选项 | `assets/audio/sfx/event_touch_it.wav` |
| AUD-031 | Boss 出场 | P0 | 已生成占位 | 音效A | 地心之影出现 | `assets/audio/sfx/boss_entrance.wav` |
| AUD-032 | Boss 回收能力触发 | P0 | 已生成占位 | 音效A | Boss 强化技能 | `assets/audio/sfx/boss_reclaim_trigger.wav` |
| AUD-033 | Boss 地心回生 | P1 | 已生成占位 | 音效A | Boss 第一次死亡复活 | `assets/audio/sfx/boss_earthcore_rebirth.wav` |
| AUD-034 | 真结局试炼回合推进 | P1 | 已生成占位 | 音效A | 试炼 5 回合 | `assets/audio/sfx/true_trial_turn_chime.wav` |
| AUD-035 | 死亡结局音效 | P2 | 已生成占位 | 音效A | 死亡结局 | `assets/audio/sfx/ending_death_stinger.wav` |
| AUD-036 | 残缺真相结局音效 | P2 | 已生成占位 | 音效A | 残缺真相结局 | `assets/audio/sfx/ending_incomplete_truth_stinger.wav` |
| AUD-037 | 真结局音效 | P1 | 已生成占位 | 音效A | 真结局 | `assets/audio/sfx/ending_true_stinger.wav` |

## 最小保底

时间不足时，至少保留：

- AUD-002、AUD-003。
- AUD-006、AUD-007、AUD-008、AUD-009。
- AUD-010、AUD-011、AUD-012、AUD-014。
- AUD-019、AUD-020、AUD-021、AUD-022、AUD-023、AUD-025。
- AUD-031、AUD-032。

其余音效可以先用通用音效或现有占位资源替代。
