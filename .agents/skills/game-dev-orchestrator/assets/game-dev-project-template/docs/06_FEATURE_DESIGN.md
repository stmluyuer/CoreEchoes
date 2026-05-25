# 06_FEATURE_DESIGN.md

本文档是新增功能设计入口，只保存功能地图和维护规则。功能细节写入 `docs/features/Fxxx-*.md`，可视化总览由 `docs/features/FEATURES.html` 生成。

## 维护规则

新增功能先写设计，再进入代码实现：

- 小改动：更新对应功能文档的目标、下一步或验收标准。
- 中等功能：新增一个 `docs/features/Fxxx-*.md`。
- 大系统：等功能文档明显过长或形成独立系统后，再拆子文档。
- 不复制 `docs/01_GAME_DESIGN.md` 中已有的玩法规则。
- 不把阶段排期写进功能设计；排期仍写 `docs/02_BACKLOG.md` 和 `docs/tasks/`。
- 涉及 Player/Client / Host / Core / Network / Godot Scene / UI 边界时，必须明确谁能请求、谁能裁定、谁只负责同步或表现。

`docs/features` 和 `docs/tasks` 的边界：

- `features/Fxxx-*.md` 写功能设计：做什么、为什么、体验流程、配置、权限、分层边界和验收。
- `tasks/Mxx*.md` 写执行路线：什么时候做、前置条件、TDD/验证命令、提交点和任务日志要求。

## 功能总览

| ID | 功能 | 状态 | 优先级 | 影响层 | 权威风险 | 下一步 | 设计文档 |
|---|---|---|---|---|---|---|---|
| F001 | 示例垂直切片 | 想法 | P0 | Core / Godot / Scene / UI / Docs | 中 | 将示例替换为项目真实第一个功能 | [F001-example-vertical-slice.md](features/F001-example-vertical-slice.md) |

## 可视化看板

本地打开：

```text
docs/features/FEATURES.html
```

更新功能文档后运行：

```powershell
python tools/update_feature_docs.py
```

该命令会校验 `docs/features/Fxxx-*.md` 顶部元数据，刷新：

```text
docs/features/feature-index.json
docs/features/FEATURES.html
```

`feature-index.json` 和 `FEATURES.html` 是生成文件，不手写维护。

