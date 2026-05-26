# assets

本目录只放全局共享素材入口。

角色、敌人、关卡等对象私有素材优先贴近对应 `game/` 子目录放置。只有字体、通用音频、shader、公共贴图、第三方共享素材等跨系统复用内容，才放到这里。

## 当前素材

- `ui/rpg_ui_pack/`：F004 UI 系统使用的 RPG UI 占位图集和像素字体，来源与授权见 [third_party/sources.md](./third_party/sources.md)。

## 归档规则

- 正式资源文件和目录优先使用 `snake_case`。
- C# 脚本按类名使用 `PascalCase`，不要为了资源命名规则改 C# 文件名。
- 第三方素材进入正式仓库前，必须先在 `third_party/sources.md` 记录来源和授权。
- 需要保留许可证全文时，放入 `third_party/licenses/`，并让文件名能对应到来源记录。
- 下载缓存、参考图、解压包和未筛选素材先放本地忽略的 `assetstemp/`，不要直接放入本目录。
- Godot 生成的 `.import` 文件应和源资源一起提交；`.godot/` 缓存、导出包和本地构建产物不放入本目录。

更多资源边界见 [../docs/features/F008-resource-organization.md](../docs/features/F008-resource-organization.md)。
