# Feature Designs

这里保存新增功能的活文档。每个大功能一个 `Fxxx-*.md`，顶部用少量元数据驱动本地功能看板。

## 当前功能

当前功能清单以 `docs/06_FEATURE_DESIGN.md` 和生成看板 `FEATURES.html` 为准，避免在多个文档里重复维护同一张表。

## 本地看板

打开：

```text
docs/features/FEATURES.html
```

刷新：

```powershell
python tools/update_feature_docs.py
```

## 功能文档模板

新增功能时参考 [TEMPLATE-feature-design.md](TEMPLATE-feature-design.md)。

注意：模板文件不要以 `F` 开头命名。`tools/update_feature_docs.py` 只把 `Fxxx-*.md` 视为正式功能文档并写入看板。

