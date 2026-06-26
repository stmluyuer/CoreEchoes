# F008 资源组织

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：基础设施 / 正式资源接入
- 主要层：资源、目录、文档
- 权威风险：Low
- 源文档：[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)、[../../assets/README.md](../../assets/README.md)

## 目标

约定资源目录、命名、第三方素材和导入规则，避免开赛后素材随意散落。

## 非目标

- 不提前制作正式资源体系。
- 不提交未确认授权的第三方素材。
- 不建立复杂内容管线。
- 不在题目未定前创建角色、敌人、关卡、道具等正式内容目录。
- 不把下载缓存、参考图、导出包或 Godot 缓存当作正式资源。

## 影响层

| 层 | 影响 |
|---|---|
| Core / 规则 | 无直接影响。资源组织不裁定玩法规则。 |
| Runtime | 无直接影响。后续 Runtime 只通过稳定 `res://` 路径或配置引用资源。 |
| Input | 无直接影响。 |
| Presentation / UI | 约定全局字体、主题、贴图、音频等共享素材的归档位置。 |
| 资源 / 配置 | 明确共享素材、对象私有素材、第三方素材、临时素材和导入产物的边界。 |
| 工具 / 文档 | 更新目录说明、第三方来源记录和提交前检查清单。 |

## 当前资源状态

- `assets/ui/rpg_ui_pack/` 保存 F004 UI 系统使用的第三方占位图集和像素字体，来源与授权已记录到 `assets/third_party/sources.md`。
- `assets/localization/ui.csv` 保存 F010 的第一版 UI 翻译表；Godot 导入生成的 `.translation` 属于导入产物，运行验证前需要确保已导入。
- `ui/theme/textures/` 保存当前 UI 面板样式资源。
- `ui/` 顶层 PNG 曾被旧 `res://scenes/game_scene.tscn` 用作背景和角色占位表现素材；该场景已清理，这些图片不是正式玩法素材，后续继续使用前需要改为稳定命名、确认来源 / 授权并归档到合适目录。

## 资源归档原则

1. 优先贴近使用者：只服务单个玩法对象、关卡或 UI 组件的素材，放在对应 `game/` 或未来 `ui/` 子目录附近。
2. 全局共享再进 `assets/`：字体、通用音频、shader、公共材质、跨系统贴图、共享第三方包放入 `assets/`。
3. 第三方先登记再采用：任何外部素材进入正式仓库前，必须记录来源、作者、授权、下载地址、导入日期和使用范围。
4. 临时素材不进正式路径：下载包、参考图、未筛选素材先放本地忽略的 `assetstemp/`，确认采用后再改名、归档和登记。
5. 路径保持可迁移：资源引用使用 `res://` 项目内路径，不依赖本机绝对路径或个人下载目录。

## 推荐目录方向

当前阶段只保留入口，不主动创建空目录。需要资源时再按下面方向创建：

```text
assets/audio/music/
assets/audio/sfx/
assets/fonts/
assets/shaders/
assets/materials/
assets/textures/
assets/third_party/
assets/third_party/licenses/
resources/items/
resources/balance/
```

目录使用建议：

| 路径 | 用途 | 创建时机 |
|---|---|---|
| `assets/audio/music/` | 跨场景 BGM | F007 音频系统或正式音乐素材出现时 |
| `assets/audio/sfx/` | 通用 SFX 和 UI 音效 | F007 音频系统或占位音效出现时 |
| `assets/fonts/` | 全局字体 | F004 UI 系统需要字体时 |
| `assets/shaders/` | 跨对象 shader | 出现共享渲染效果时 |
| `assets/materials/` | 跨对象材质 | 3D 或共享材质出现时 |
| `assets/textures/` | 跨系统公共贴图 | 多处复用的贴图出现时 |
| `assets/third_party/` | 第三方共享素材和来源记录 | 已存在，正式采用第三方素材前必须更新 |
| `resources/` | 跨系统 `.tres` / `.res` 数据资源 | Game Jam 题目和数据边界明确后 |

对象私有素材示例：

```text
game/player/assets/
game/items/coin/assets/
ui/menus/assets/
```

这些目录只有在对应功能或对象真实存在时才创建。

## 命名规则

- Godot 目录、场景和资源文件优先使用 `snake_case`，例如 `main_menu.tscn`、`button_click.ogg`、`default_theme.tres`。
- C# 类型、`.cs` 文件和 Godot 节点使用 `PascalCase`，例如 `Player.cs`、`MainMenu`。
- 私有字段使用 `_camelCase`。
- 临时资源文件名前缀使用 `tmp_`，正式采用前必须改名。
- 占位资源文件名前缀使用 `placeholder_`，并在对应任务交付中说明替换条件。
- 第三方素材保留原始包名时，应放在清晰的第三方目录中；拆分采用时，来源仍要能追溯到 `assets/third_party/sources.md`。

## Godot 导入与版本控制

- 导入后的 `<asset>.import` 文件包含导入配置，应随源资源提交。
- `.godot/` 和其中的 `imported/` 缓存不提交。
- 不提交 `exports/`、`build/`、`dist/`、临时下载包、压缩包缓存或本地日志。
- 如果某个目录不希望 Godot 扫描导入，放置空的 `.gdignore`。当前 `assetstemp/` 已用于这个目的。
- 资源路径大小写必须稳定，避免在不同平台和导出包中出现路径大小写问题。

## 第三方资源登记字段

第三方素材进入正式仓库时，在 [../../assets/third_party/sources.md](../../assets/third_party/sources.md) 增加一条记录，至少包含：

| 字段 | 说明 |
|---|---|
| 名称 | 素材包或单个素材名称 |
| 作者 / 来源方 | 作者、团队或平台 |
| 下载地址 | 可追溯 URL 或来源说明 |
| 授权 | 许可证名称或使用条款摘要 |
| 许可证文件 | 如需要保留全文，放入 `assets/third_party/licenses/` |
| 导入日期 | 加入正式仓库的日期 |
| 使用范围 | 全局共享、某个对象、某个 UI 或仅占位 |
| 备注 | 署名要求、禁止事项、是否可商用、是否可修改 |

禁止采用授权不明、署名要求无法满足、禁止再分发或和 Game Jam 提交规则冲突的素材。

## 开发流程

```text
下载或生成素材
-> 放入本地 assetstemp/
-> 筛选实际采用文件
-> 确认授权和用途
-> 改为项目命名规范
-> 归档到 assets/、game/ 或 ui/
-> 记录第三方来源
-> 用 Godot 打开或运行相关场景触发导入
-> 提交源文件和 .import，排除缓存与导出产物
```

## 边界约束

- 资源组织只定义存放、命名、授权和提交规则，不定义玩法机制。
- UI、Presentation 或 Audio 可以引用资源，但不能因为资源配置直接裁定 Core 规则结果。
- `resources/` 只放跨系统共享数据；只服务单个对象的 `.tres` 应贴近对象目录。
- `addons/` 主要放第三方插件或需要保持原始结构的第三方包；共享素材默认仍通过 `assets/third_party/` 登记。
- 大型素材或平台专用素材是否进入仓库，等 Game Jam 题目、提交限制和目标平台明确后再决定。

## 验收标准

1. Given 新增资源，When 提交前检查，Then 能说明资源用途和来源。
2. Given 第三方素材加入，When 查看 `assets/third_party/sources.md`，Then 能找到名称、作者、授权、来源地址、导入日期和使用范围。
3. Given Godot 导入资源，When 检查路径，Then 使用项目内 `res://` 路径，不依赖本机绝对路径。
4. Given 导入后的资源被提交，When 查看 Git 变更，Then 源文件和对应 `.import` 可以提交，`.godot/` 缓存不提交。
5. Given 只服务单个对象的素材，When 归档，Then 优先贴近对应 `game/` 或 `ui/` 子目录，而不是放入全局 `assets/`。
6. Given 下载缓存或未筛选素材，When 检查仓库，Then 它仍位于被忽略的 `assetstemp/` 或未进入正式提交。

## 验证方式

- 手动检查目录和命名。
- 提交前检查授权和生成物。
- 检查 Markdown 链接和路径是否真实存在。
- 后续有真实资源后，用 Godot 打开项目确认导入无错误。

## 参考资料

- Godot 官方文档：[Project organization](https://docs.godotengine.org/en/stable/getting_started/workflow/project_setup/project_organization.html)
- Godot 官方文档：[Import process](https://docs.godotengine.org/en/stable/tutorials/assets_pipeline/import_process.html)

## 开放问题

- Game Jam 题目、资源风格和提交平台尚未公布，暂不决定具体美术、音频、字体或大体量素材策略。
- 是否需要 Git LFS 或外部素材包管理，等真实素材体量和平台限制明确后再判断。

## 实现交接提示

1. 先读本文件、[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md) 和 [../../assets/README.md](../../assets/README.md)。
2. 不要提前创建空的正式资源目录；只有在真实资源或功能需要时创建。
3. 新增第三方素材前，先更新来源和授权记录。
4. 完成后报告新增资源、来源记录、Godot 导入结果、未验证项和剩余风险。
