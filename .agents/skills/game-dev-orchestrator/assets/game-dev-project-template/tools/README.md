# tools/README.md

这里是与文档模板配套的本地工具。所有命令默认在项目根目录运行。

## 任务日志

创建单条源日志：

```powershell
python tools/new_task_log.py --title "任务标题" --actor "codex" --slug "short-slug"
```

校验源日志、刷新 JSON 索引和 HTML 页面：

```powershell
python tools/update_task_logs.py
```

生成物：

```text
docs/tasks/ai-change-log.json
docs/tasks/AI_CHANGELOG.html
```

## 功能看板

校验 `docs/features/Fxxx-*.md` 顶部元数据，刷新本地看板：

```powershell
python tools/update_feature_docs.py
```

生成物：

```text
docs/features/feature-index.json
docs/features/FEATURES.html
```

## Core 边界检查

```powershell
powershell -ExecutionPolicy Bypass -File tools/check_core_boundaries.ps1 -CorePath "Assets/_Project/Scripts/Core"
```

按项目实际技术栈调整脚本中的禁止引用列表。

## Unity batchmode

检查项目是否已被 Editor 打开：

```powershell
powershell -ExecutionPolicy Bypass -File tools/check_unity_project_available.ps1 -ProjectPath "."
```

通用 Windows 构建包装脚本：

```powershell
powershell -ExecutionPolicy Bypass -File tools/build_windows.ps1 -UnityExe "C:\Program Files\Unity\Hub\Editor\[VERSION]\Editor\Unity.exe" -ProjectPath "." -BuildMethod "[NAMESPACE].Editor.BuildWindowsPlayer" -OutputPath "build\Windows\[PROJECT_NAME].exe"
```

