# F008 资源组织

## 元数据

- 状态：Draft
- 优先级：P1
- 适用阶段：Game Jam 前准备
- 主要层：资源、目录、文档
- 权威风险：Low
- 源文档：[../04_PROJECT_STRUCTURE.md](../04_PROJECT_STRUCTURE.md)

## 目标

约定资源目录、命名、第三方素材和导入规则，避免开赛后素材随意散落。

## 非目标

- 不提前制作正式资源体系。
- 不提交未确认授权的第三方素材。
- 不建立复杂内容管线。

## 推荐方向

```text
assets/audio/music/
assets/audio/sfx/
assets/fonts/
assets/shaders/
assets/materials/
assets/textures/
assets/third_party/
resources/items/
resources/balance/
```

实际目录等需要时再创建。

## 命名规则

- C# 类型、文件和 Godot 节点使用 `PascalCase`。
- 私有字段使用 `_camelCase`。
- 第三方资源记录来源、许可证和作者。
- 临时资源使用 `tmp_` 或在文档中标记，避免误提交为正式素材。

## 验收标准

1. Given 新增资源，When 提交前检查，Then 能说明资源用途和来源。
2. Given 第三方素材加入，When 查看目录，Then 位于 `addons/` 或 `assets/third_party/` 等明确位置。
3. Given Godot 导入资源，When 检查路径，Then 不依赖本机绝对路径。

## 验证方式

- 手动检查目录和命名。
- 提交前检查授权和生成物。
