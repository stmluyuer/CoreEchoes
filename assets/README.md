# assets

本目录只放全局共享素材入口。

角色、敌人、关卡等对象私有素材优先贴近对应 `game/` 子目录放置。只有字体、通用音频、shader、公共贴图、第三方共享素材等跨系统复用内容，才放到这里。

## 当前素材

- `ui/rpg_ui_pack/`：F004 UI 系统使用的 RPG UI 占位图集和像素字体，来源与授权见 [third_party/sources.md](./third_party/sources.md)。
- `localization/ui.csv`：F010 多语言切换使用的 UI 翻译表。Godot 导入生成的 `.translation` 属于导入产物，运行本地化验证前需要确保项目已导入。
- `audio/music/main_menu_loop.wav`：F007 音频系统使用的自制占位测试 BGM，用于验证 BGM 总线和音量。
- `audio/sfx/placeholder_hit.wav`：F007 音频系统使用的自制占位测试 SFX。
- `audio/sfx/ui/ui_confirm.wav`、`audio/sfx/ui/ui_cancel.wav`：F007 音频系统使用的自制占位测试 UI 音效。
- `audio/generated_audio_manifest.json`：`docs/production/AUDIO_TASKS.md` 对应的程序化占位音频清单；部分运行时资源已由 `assetstemp/www` 中的正式音频替换，当前播放入口以 `assets/data/presentation/audio_manifest.json` 为准。
- `audio/music/main_menu_theme.wav`、`audio/music/combat_cavern_loop.wav`、`audio/music/boss_debt_reclaim_loop.wav`、`audio/music/true_trial_echo_loop.wav`、`audio/music/ending_screen_loop.wav`：音频需求表生成的 BGM 源文件，其中普通战斗 BGM 已替换为正式音频。
- `audio/music/*.ogg`：上述 BGM 的发布包运行时版本，用于降低 Windows 导出包体。
- `audio/sfx/` 与 `audio/sfx/ui/` 下的新增 WAV：音频需求表生成的战斗、P 键、Boss、商店、事件、结局和 UI 音效；AUD-008 到 AUD-035 中可确定对应关系的资源已替换为正式音频。
- `audio/sfx/formal_candidates/`：来自 `assetstemp/www` 的唯一正式音频候选，当前没有足够安全的运行时事件映射，先纳入项目资源区等待音效负责人确认用途。

## 归档规则

- 正式资源文件和目录优先使用 `snake_case`。
- C# 脚本按类名使用 `PascalCase`，不要为了资源命名规则改 C# 文件名。
- 第三方素材进入正式仓库前，必须先在 `third_party/sources.md` 记录来源和授权。
- 需要保留许可证全文时，放入 `third_party/licenses/`，并让文件名能对应到来源记录。
- 下载缓存、参考图、解压包和未筛选素材先放本地忽略的 `assetstemp/`，不要直接放入本目录。
- Godot 生成的 `.import` 文件应和源资源一起提交；`.godot/` 缓存、导出包和本地构建产物不放入本目录。
- 自制占位音频可以直接放入 `assets/audio/`；如果替换为第三方或外部生成素材，必须补充来源和授权记录。
- 当前 `docs/production/AUDIO_TASKS.md` 对应的新增音频由 `scripts/generate_audio_tasks.py` 本地程序化合成，不包含第三方素材；正式替换时优先保持语义化文件名并更新 manifest。
- 上述新增音频已注册到 `AudioManager`，并由主菜单与战斗 HUD 的表现层事件请求播放；规则层不直接引用音频资源。
- `audio/sfx/formal_candidates/` 下的候选资源不在 `AudioManager` 默认 manifest 中播放；确认用途后再改名迁入对应语义路径或新增播放 ID。
- 当前 `res://scenes/game_scene.tscn` 引用的顶层 `ui/*.PNG` 是临时占位表现素材，不归入本目录；若后续继续作为《地心回响》正式资源使用，需要按 F008 规则改名、归档并记录来源。
- 正式战斗卡牌图标、P 键图标、低语音效、Boss 表现和结局素材尚未建立。进入 F012-F018 实现时，先判断素材是全局共享、UI 资源，还是某个玩法对象的私有资源，再决定是否放入本目录。

更多资源边界见 [../docs/features/F008-resource-organization.md](../docs/features/F008-resource-organization.md)。
