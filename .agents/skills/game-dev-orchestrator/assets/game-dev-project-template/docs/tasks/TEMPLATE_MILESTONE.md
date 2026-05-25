# Mxx_MILESTONE_NAME.md

## 里程碑目标

说明本里程碑要交付的最小可验证结果。

## 当前完成状态

状态：未开始

已完成：

- 无。

缺口：

- 待补。

## 前置条件

- 已阅读 `docs/README.md`。
- 已阅读 `docs/03_DEV_WORKFLOW.md`。
- 已确认不会破坏 Core / Engine / UI 边界。

## 输入文档

- `docs/00_PROJECT_BRIEF.md`
- `docs/01_GAME_DESIGN.md`
- `docs/02_BACKLOG.md`
- `docs/features/Fxxx-*.md`

## 推荐 Git 分支名

```text
feature/mxx-milestone-name
```

## 具体任务列表

1. 写 Red 测试或最小验证。
2. 实现最小功能。
3. 接入表现或运行入口。
4. 运行验证。
5. 写任务日志并提交。

## BDD / TDD 要求

Core 规则必须在正式 `*Tests` 中写入中文 Given / When / Then 行为注释，并包含 Arrange / Act / Assert 和正式断言。

## 人工试玩 / 人工检查验证点

- `[CHECK_1]`
- `[CHECK_2]`

## 不允许顺手做的内容

- 不做本里程碑外的 P1 / P2。
- 不重构无关模块。
- 不让 UI 或表现层裁定核心结果。

## 推荐提交点

完成可验证切片后提交：

```text
Mxx: 中文简短说明
```

## 完成后如何记录任务日志

```powershell
python tools/new_task_log.py --title "Mxx 中文标题" --actor "codex" --slug "mxx-short-slug"
python tools/update_task_logs.py
```

