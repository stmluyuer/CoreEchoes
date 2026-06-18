# F009 导出检查

## 元数据

- 状态：Done
- 优先级：P1
- 适用阶段：导出准备 / 提交前
- 主要层：构建、导出、QA、文档
- 权威风险：Low
- 源文档：[../00_PROJECT_BRIEF.md](../00_PROJECT_BRIEF.md)、[../03_DEV_WORKFLOW.md](../03_DEV_WORKFLOW.md)

## 目标

提前记录导出检查项，避免 Game Jam 最后阶段才发现导出模板、平台设置或本地冒烟问题。
当前仓库已有 Windows Desktop 基础 `export_presets.cfg`，本功能已收口：已记录导出前检查、目录规则和 Git 忽略规则，用户已确认导出检查和本地冒烟准备完成，当前可以进入后续导出。

## 非目标

- 不承诺正式发布流程。
- 不配置未知平台的签名、证书或商店信息。
- 不提交导出包。
- 不在目标平台未定时创建签名、商店、移动端或 Web 等正式发布 preset。
- 不执行安装包签名、商店上传或 CI 发布。

## 当前实现状态

已知：

- 已有 `export_presets.cfg`，包含一个 `Windows Desktop` preset。
- 当前 preset 输出路径为 `Build/CoreEchoes.zip`，`runnable=true`，`export_filter="all_resources"`，`binary_format/embed_pck=true`。
- 当前 preset 未配置自定义模板、签名、公司名、产品名、账号、证书、密钥或个人绝对路径。
- 已新增本地 Windows 导出脚本：`scripts/export-windows.ps1` 负责按 `debug` / `release` 调用 Godot CLI，根目录 `build-windows.bat` 只作为便捷入口。
- 脚本会按 `-Godot` 参数、`GODOT_BIN` 环境变量、PATH 中的 `godot` / `godot.exe`、项目本地 `tools/` 目录和本机默认候选路径顺序解析 Godot 可执行文件；找不到时输出明确修复方式。
- 脚本默认输出到 `exports/windows/debug/CoreEchoes.exe` 或 `exports/windows/release/CoreEchoes.exe`，不改变现有 preset 内的默认 `Build/CoreEchoes.zip` 配置。
- 用户已确认 O08 / F009 导出检查和本地冒烟准备完成，当前可以导出。

本轮未复跑：

- Codex 未在当前会话重新运行 Godot 导出命令。
- Codex 未在当前会话重新启动导出包做本地冒烟。

风险：

- 最终提交前仍建议复查 preset 敏感字段和导出包内容。
- 当前输出目录是 `Build/`；如果后续在大小写敏感环境中协作，需要确认 `.gitignore` 明确覆盖该路径，或统一改到已忽略的 `exports/` / `builds/`。
- `export_filter="all_resources"` 会把 `res://` 下所有资源纳入导出候选；正式提交前需要确认临时验证场景、占位素材和文档是否符合提交平台要求。

## 导出前检查清单

目标平台和提交规则确认前：

- 目标平台：记录 Game Jam 官方要求的平台、架构、压缩格式和提交入口。
- Godot 版本：确认本机 Godot 版本与项目配置兼容，优先用编辑器检查升级或导入提示。
- 导出模板：确认对应 Godot 版本的导出模板已安装；未安装时只记录待办，不在本轮下载或配置。
- 主场景：确认 `project.godot` 的默认运行场景仍是预期入口。
- 渲染后端：确认目标平台支持当前 `gl_compatibility` 设置，若平台要求不同，单独开任务评估。
- .NET 运行条件：确认目标平台支持 Godot .NET 导出，并记录本机 SDK / 模板缺口。
- 第三方资源：确认正式进入导出的资源都有来源和授权记录，不把 `assetstemp/` 当作正式资源。
- 调试内容：确认临时验证场景、Debug 日志、截图、录屏和本地存档不会被当作发布内容。
- 敏感信息：检查证书、密钥、账号、签名路径、绝对本机路径和服务凭据没有进入待提交文件。

配置 export preset 之前：

- `export_presets.cfg` 是否提交：Godot 4.1+ 通常可提交团队共享导出配置，但提交前仍必须检查敏感字段；Godot 3.x / 4.0 或未知来源 preset 需要更谨慎。
- `.godot/export_credentials.cfg`：视为本机敏感凭据文件，不提交。
- 导出过滤：确认 `docs/`、`assetstemp/`、临时素材、日志、截图、录屏、构建缓存和工具目录不会进入正式包。
- 输出路径：统一输出到项目根目录下被忽略的本地导出目录，不直接导出到 `assets/`、`game/`、`scenes/` 或 `docs/`。

当前 Windows Desktop preset 已存在时：

- 复查 `export_presets.cfg`，确认没有证书、密钥、平台账号、签名文件路径、SSH 私有配置或个人绝对路径。
- 复查输出路径，确认导出结果仍落在本地构建目录，且导出包不会被提交。
- 如果需要调整输出目录，优先使用已明确忽略的 `exports/` 或 `builds/`；若继续使用当前 `Build/`，需要同步确认 `.gitignore` 对大小写敏感环境的覆盖。
- 在目标平台确认前，不把当前 Windows Desktop preset 解释为最终发布承诺。

提交前：

- 运行 `git status --short`，确认没有导出包、缓存、临时工具、签名凭据或本机路径配置。
- 若新增或修改 `export_presets.cfg`，检查文件中没有密码、证书、密钥、平台账号、签名文件路径或个人绝对路径。
- 若需要保留导出说明，只提交 Markdown 文档，不提交导出产物本身。

## 导出目录规则

- 推荐本地导出根目录：`exports/`。
- 推荐按平台和构建类型分层：`exports/<platform>/<build_type>/`，例如 `exports/windows/debug/`、`exports/web/release/`。
- Windows 本地脚本默认使用 `exports/windows/debug/` 和 `exports/windows/release/`；命令行参数可覆盖输出根目录。
- 一次性平台包、压缩包和安装包统一放入 `exports/` 或 `builds/` 下，不放在项目根目录。
- 临时 Web 导出可放入 `web_export/` 或 `html5_export/`，只用于本机检查。
- Steam、itch.io、butler 等平台工具输出放入对应本地目录，例如 `steam_build/`、`steam_depot/`、`itch_build/` 或 `butler_build/`。
- 不把导出目录放进 `assets/`、`resources/`、`game/`、`scenes/`、`addons/`、`docs/` 或 `tests/`。
- 不在正式资源目录中存放 `.exe`、`.pck`、`.apk`、`.aab`、`.ipa`、`.wasm`、`.zip`、`.dmg`、`.app`、符号文件或调试转储。
- 如果某个平台要求额外工程目录，例如自定义 Android 模板，需要单独说明哪些文件可提交，哪些本地构建缓存继续忽略。

## Git 忽略规则

当前 `.gitignore` 已覆盖以下导出相关规则：

- 忽略 Godot 缓存：`/.godot/`、`/.import/`。
- 忽略本地构建输出：`/export/`、`/exports/`、`/build/`、`/builds/`、`/dist/`、`/release/`、`/releases/`、`/artifacts/`、`/packages/`。
- 忽略常见平台输出：`*.pck`、`*.zip`、`*.exe`、`*.app`、`*.dmg`、`*.apk`、`*.aab`、`*.ipa`、`*.wasm`、`*.symbols`、`*.debug`、`*.dSYM`。
- 忽略平台发布工具输出：`/itch_build/`、`/butler_build/`、`/steam_build/`、`/steam_depot/`、`/web_export/`、`/html5_export/`。
- 忽略 Android / Apple 签名材料：`*.keystore`、`*.jks`、`*.mobileprovision`、`*.provisionprofile`、`*.p8`、`*.p12`。
- 忽略本地日志、截图、录屏、存档、工具和临时目录：`/logs/`、`/screenshots/`、`/captures/`、`/recordings/`、`/save/`、`/saves/`、`/tools/`、`/assetstemp/`、`/tmp/`。
- 忽略通用密钥和环境文件：`.env`、`.env.*`、`*.pem`、`*.key`、`credentials*.json`、`service-account*.json`。

`export_presets.cfg` 暂不默认忽略。当前已创建该文件，后续按以下规则处理：

- Godot 4.1+：可考虑提交，用于共享平台、资源过滤和包名等配置；提交前必须做敏感字段检查。
- Godot 3.x / 4.0 或无法确认来源：如文件可能包含凭据，先不要提交，或在 `.gitignore` 中临时取消 `export_presets.cfg` 忽略注释。
- 无论是否提交 preset，导出凭据、签名文件、密钥和个人绝对路径都不进入 Git。

## 验收标准

1. Given 目标平台尚未确定，When 开始导出准备，Then 文档能说明哪些检查必须等平台确定后完成。
2. Given 准备配置 export preset，When 查看本文档，Then 能找到导出目录、输出文件和敏感信息检查规则。
3. Given 准备提交，When 检查 Git，Then 导出包、本地缓存、签名凭据和敏感字段不会被提交。
4. Given 当前 Windows Desktop preset 已存在，When 查看交付范围，Then 能区分“已有基础 preset”“本地导出脚本”和“用户确认的本地冒烟收口”。
5. Given 准备正式导出，When 执行导出前检查，Then 已确认导出模板、输出目录、敏感字段和第三方资源授权。

## 验证方式

- 当前验证：检查 Markdown 结构、路径、`export_presets.cfg` 和 `.gitignore` 规则是否与当前仓库一致。
- 完成依据：用户在 2026-06-18 确认 O08 / F009 导出检查和本地冒烟准备已完成，当前可以导出。
- 本轮 Codex 未重新运行 Godot 导出命令或启动导出包；对应结果以用户本机确认为准。
- 后续正式提交前，基于最终版本再次复查导出包启动、提交平台要求和提交材料。

## 外部参考

- Godot Exporting projects：导出模板、`export_presets.cfg` 和 `.godot/export_credentials.cfg` 的职责。
- Godot Version control systems：Godot 项目的版本控制忽略建议与敏感凭据提醒。
