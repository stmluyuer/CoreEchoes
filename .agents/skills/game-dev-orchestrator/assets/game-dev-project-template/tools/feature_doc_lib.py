from __future__ import annotations

import argparse
import html
import json
import re
from dataclasses import dataclass
from pathlib import Path
from typing import Any


ROOT = Path(__file__).resolve().parents[1]
DEFAULT_FEATURES_ROOT = Path("docs/features")
DEFAULT_FEATURE_INDEX_PATH = Path("docs/features/feature-index.json")
DEFAULT_FEATURE_HTML_PATH = Path("docs/features/FEATURES.html")
FEATURE_FILE_PATTERN = re.compile(r"^F\d{3}-[a-z0-9][a-z0-9-]*\.md$")
REQUIRED_META_FIELDS = [
    "id",
    "title",
    "status",
    "priority",
    "layers",
    "authorityRisk",
    "next",
    "summary",
]


@dataclass(frozen=True)
class LoadedFeature:
    path: Path
    relative_path: str
    metadata: dict[str, Any]


def project_path(path: str | Path) -> Path:
    candidate = Path(path)
    if candidate.is_absolute():
        return candidate
    return ROOT / candidate


def to_project_relative(path: Path) -> str:
    return path.resolve().relative_to(ROOT).as_posix()


def write_text_if_changed(path: str | Path, content: str) -> bool:
    target = project_path(path)
    target.parent.mkdir(parents=True, exist_ok=True)
    old = target.read_text(encoding="utf-8") if target.exists() else None
    if old == content:
        return False
    target.write_text(content, encoding="utf-8", newline="\n")
    return True


def dump_json(data: Any) -> str:
    return json.dumps(data, ensure_ascii=False, indent=2) + "\n"


def require(condition: bool, message: str) -> None:
    if not condition:
        raise SystemExit(message)


def html_text(value: Any) -> str:
    return html.escape("" if value is None else str(value))


def data_value(value: Any) -> str:
    return html_text(value).lower()


def parse_inline_list(value: str) -> list[str]:
    inner = value.strip()[1:-1].strip()
    if not inner:
        return []
    return [item.strip().strip("\"'") for item in inner.split(",") if item.strip()]


def parse_front_matter(content: str, relative_path: str) -> dict[str, Any]:
    lines = content.splitlines()
    require(lines and lines[0].strip() == "---", f"Feature doc '{relative_path}' must start with front matter.")
    try:
        end = lines[1:].index("---") + 1
    except ValueError as exc:
        raise SystemExit(f"Feature doc '{relative_path}' front matter is not closed.") from exc

    metadata: dict[str, Any] = {}
    for line in lines[1:end]:
        stripped = line.strip()
        if not stripped or stripped.startswith("#"):
            continue
        require(":" in stripped, f"Feature doc '{relative_path}' has bad front matter line: {line}")
        key, raw_value = stripped.split(":", 1)
        value = raw_value.strip()
        if value.startswith("[") and value.endswith("]"):
            metadata[key.strip()] = parse_inline_list(value)
        else:
            metadata[key.strip()] = value.strip("\"'")
    return metadata


def load_feature_docs(features_root: str | Path = DEFAULT_FEATURES_ROOT) -> list[LoadedFeature]:
    root = project_path(features_root)
    require(root.exists(), f"Feature docs root does not exist: {root}")
    files = sorted(path for path in root.glob("F*.md") if path.is_file())
    require(files, f"No feature design Markdown files found under {root}")

    loaded: list[LoadedFeature] = []
    for path in files:
        relative_path = to_project_relative(path)
        require(FEATURE_FILE_PATTERN.match(path.name) is not None, f"Bad feature doc filename: {relative_path}")
        content = path.read_text(encoding="utf-8-sig")
        metadata = parse_front_matter(content, relative_path)
        loaded.append(LoadedFeature(path=path, relative_path=relative_path, metadata=metadata))
    return loaded


def validate_feature_docs(features_root: str | Path = DEFAULT_FEATURES_ROOT) -> list[LoadedFeature]:
    loaded = load_feature_docs(features_root)
    ids: dict[str, str] = {}
    for item in loaded:
        metadata = item.metadata
        for field in REQUIRED_META_FIELDS:
            require(field in metadata, f"Feature doc '{item.relative_path}' is missing front matter field: {field}")

        feature_id = str(metadata["id"]).strip()
        require(re.fullmatch(r"F\d{3}", feature_id) is not None, f"Feature doc '{item.relative_path}' has bad id: {feature_id}")
        require(item.path.name.startswith(feature_id + "-"), f"Feature doc '{item.relative_path}' filename must start with {feature_id}-")
        if feature_id in ids:
            raise SystemExit(f"Duplicate feature id '{feature_id}' in '{item.relative_path}' and '{ids[feature_id]}'.")
        ids[feature_id] = item.relative_path

        for field in ["title", "status", "priority", "authorityRisk", "next", "summary"]:
            require(str(metadata[field]).strip() != "", f"Feature doc '{item.relative_path}' field '{field}' cannot be empty.")
        require(isinstance(metadata["layers"], list), f"Feature doc '{item.relative_path}' field 'layers' must be an inline list.")
        require(len(metadata["layers"]) > 0, f"Feature doc '{item.relative_path}' field 'layers' cannot be empty.")
    return loaded


def feature_index(features_root: str | Path = DEFAULT_FEATURES_ROOT) -> dict[str, Any]:
    entries = []
    for item in sorted(validate_feature_docs(features_root), key=lambda value: value.metadata["id"]):
        entry = dict(item.metadata)
        entry["sourcePath"] = item.relative_path
        entry["doc"] = item.path.name
        entries.append(entry)
    return {
        "schemaVersion": 1,
        "generatedBy": "tools/generate_feature_docs.py",
        "sourceDirectory": Path(features_root).as_posix(),
        "entries": entries,
    }


def generate_feature_html(features_root: str | Path = DEFAULT_FEATURES_ROOT) -> str:
    index = feature_index(features_root)
    cards: list[str] = []
    for entry in index["entries"]:
        layers = entry.get("layers", [])
        layers_text = " / ".join(map(str, layers))
        search_text = "\n".join(
            [
                str(entry.get("id", "")),
                str(entry.get("title", "")),
                str(entry.get("status", "")),
                str(entry.get("priority", "")),
                layers_text,
                str(entry.get("authorityRisk", "")),
                str(entry.get("next", "")),
                str(entry.get("summary", "")),
                str(entry.get("sourcePath", "")),
            ]
        )
        cards.append(
            f"""<article class="feature-card" data-status="{data_value(entry.get("status"))}" data-layer="{data_value(layers_text)}" data-search="{html_text(search_text)}">
  <div class="card-topline">
    <span class="badge id">{html_text(entry.get("id"))}</span>
    <span class="badge priority">{html_text(entry.get("priority"))}</span>
    <span class="badge status">{html_text(entry.get("status"))}</span>
    <span class="badge risk">权威风险：{html_text(entry.get("authorityRisk"))}</span>
  </div>
  <h2>{html_text(entry.get("title"))}</h2>
  <p class="summary">{html_text(entry.get("summary"))}</p>
  <dl class="facts">
    <div><dt>影响层</dt><dd>{html_text(layers_text)}</dd></div>
    <div><dt>下一步</dt><dd>{html_text(entry.get("next"))}</dd></div>
    <div><dt>设计文档</dt><dd><a href="{html_text(entry.get("doc"))}">{html_text(entry.get("doc"))}</a></dd></div>
  </dl>
</article>"""
        )

    source = html_text(index["sourceDirectory"])
    return f"""<!doctype html>
<html lang="zh-CN">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Game Project Features</title>
  <style>
    :root {{ --bg: #f6f7f9; --panel: #ffffff; --text: #1f2937; --muted: #667085; --line: #d9dee7; --accent: #1677ff; --accent-weak: #e8f2ff; --ok: #16803c; --warn: #a15c00; --danger: #9f1239; --shadow: 0 12px 28px rgba(15, 23, 42, 0.08); }}
    * {{ box-sizing: border-box; }}
    body {{ margin: 0; background: var(--bg); color: var(--text); font-family: "Segoe UI", "Microsoft YaHei", Arial, sans-serif; line-height: 1.55; }}
    header {{ background: #ffffff; border-bottom: 1px solid var(--line); }}
    .header-inner, main {{ width: min(1180px, calc(100% - 32px)); margin: 0 auto; }}
    .header-inner {{ padding: 28px 0 20px; }}
    h1 {{ margin: 0 0 8px; font-size: 28px; line-height: 1.2; letter-spacing: 0; }}
    .subtitle {{ margin: 0; color: var(--muted); max-width: 820px; }}
    .toolbar {{ margin-top: 18px; display: grid; gap: 12px; grid-template-columns: minmax(220px, 1fr) auto auto; align-items: center; }}
    input[type="search"] {{ width: 100%; min-height: 42px; border: 1px solid var(--line); border-radius: 8px; padding: 0 13px; font-size: 15px; background: #ffffff; color: var(--text); }}
    .filters {{ display: flex; flex-wrap: wrap; gap: 8px; }}
    button {{ min-height: 38px; border: 1px solid var(--line); background: #ffffff; color: var(--text); border-radius: 8px; padding: 0 12px; cursor: pointer; font-size: 14px; }}
    button.active {{ background: var(--accent); color: #ffffff; border-color: var(--accent); }}
    .stats {{ display: flex; gap: 10px; color: var(--muted); font-size: 14px; justify-content: flex-end; flex-wrap: wrap; margin-top: 12px; }}
    main {{ padding: 22px 0 40px; }}
    .feature-list {{ display: grid; gap: 14px; }}
    .feature-card {{ background: var(--panel); border: 1px solid var(--line); border-radius: 8px; padding: 18px; box-shadow: var(--shadow); }}
    .card-topline {{ display: flex; flex-wrap: wrap; gap: 8px; align-items: center; margin-bottom: 10px; }}
    .badge {{ display: inline-flex; min-height: 24px; align-items: center; border-radius: 999px; padding: 0 9px; font-size: 12px; border: 1px solid var(--line); background: #f8fafc; }}
    .badge.priority {{ background: #fff4df; color: var(--warn); border-color: #f4d6a3; }}
    .badge.status {{ background: #eaf8ef; color: var(--ok); border-color: #bfe7ca; }}
    .badge.risk {{ background: #fff1f2; color: var(--danger); border-color: #fecdd3; }}
    h2 {{ margin: 0; font-size: 21px; line-height: 1.3; letter-spacing: 0; }}
    a {{ color: var(--accent); text-decoration: none; }}
    a:hover {{ text-decoration: underline; }}
    .summary {{ color: var(--muted); margin: 8px 0 14px; }}
    .facts {{ display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 10px; margin: 0; }}
    .facts div {{ border: 1px solid var(--line); border-radius: 8px; padding: 10px; background: #fbfcfe; min-width: 0; }}
    dt {{ color: var(--muted); font-size: 12px; margin-bottom: 3px; }}
    dd {{ margin: 0; font-weight: 650; overflow-wrap: anywhere; }}
    code {{ font-family: "Cascadia Mono", Consolas, monospace; font-size: 13px; overflow-wrap: anywhere; }}
    .empty {{ display: none; padding: 18px; border: 1px dashed var(--line); border-radius: 8px; background: #ffffff; color: var(--muted); text-align: center; }}
    @media (max-width: 900px) {{ .toolbar {{ grid-template-columns: 1fr; }} .stats {{ justify-content: flex-start; }} .facts {{ grid-template-columns: 1fr; }} }}
    @media (max-width: 560px) {{ .header-inner, main {{ width: min(100% - 20px, 1180px); }} h1 {{ font-size: 23px; }} .feature-card {{ padding: 14px; }} }}
  </style>
</head>
<body>
  <header>
    <div class="header-inner">
      <h1>Game Project Feature Board</h1>
      <p class="subtitle">Generated from feature Markdown files under <code>{source}</code>. Edit each feature document, then regenerate this page.</p>
      <div class="toolbar">
        <input id="searchInput" type="search" placeholder="搜索功能名、层级、下一步...">
        <div class="filters" aria-label="Status filters">
          <button class="active" data-filter-status="all">全部状态</button>
          <button data-filter-status="想法">想法</button>
          <button data-filter-status="已设计">已设计</button>
          <button data-filter-status="实现中">实现中</button>
          <button data-filter-status="已完成">已完成</button>
          <button data-filter-status="暂缓">暂缓</button>
        </div>
        <div class="filters" aria-label="Layer filters">
          <button class="active" data-filter-layer="all">全部层级</button>
          <button data-filter-layer="core">Core</button>
          <button data-filter-layer="authority">Authority</button>
          <button data-filter-layer="network">Network</button>
          <button data-filter-layer="godot">Godot</button>
          <button data-filter-layer="scene">Scene</button>
          <button data-filter-layer="ui">UI</button>
          <button data-filter-layer="docs">Docs</button>
        </div>
      </div>
      <div class="stats">
        <span>Generator: tools/generate_feature_docs.py</span>
        <span>Source: {source}</span>
        <span>Total: {len(index["entries"])}</span>
        <span id="visibleCount">Visible: {len(index["entries"])}</span>
      </div>
    </div>
  </header>
  <main>
    <div class="feature-list" id="featureList">
      {chr(10).join(cards)}
    </div>
    <div class="empty" id="emptyState">没有匹配的功能。</div>
  </main>
  <script>
    const searchInput = document.getElementById('searchInput');
    const cards = Array.from(document.querySelectorAll('.feature-card'));
    const visibleCount = document.getElementById('visibleCount');
    const emptyState = document.getElementById('emptyState');
    let activeStatus = 'all';
    let activeLayer = 'all';
    function applyFilters() {{
      const query = searchInput.value.trim().toLowerCase();
      let count = 0;
      cards.forEach((card) => {{
        const status = card.dataset.status || '';
        const layer = card.dataset.layer || '';
        const search = card.dataset.search || '';
        const matchesStatus = activeStatus === 'all' || status.includes(activeStatus.toLowerCase());
        const matchesLayer = activeLayer === 'all' || layer.includes(activeLayer);
        const matchesSearch = query.length === 0 || search.toLowerCase().includes(query);
        const visible = matchesStatus && matchesLayer && matchesSearch;
        card.style.display = visible ? '' : 'none';
        if (visible) {{ count += 1; }}
      }});
      visibleCount.textContent = 'Visible: ' + count;
      emptyState.style.display = count === 0 ? 'block' : 'none';
    }}
    document.querySelectorAll('[data-filter-status]').forEach((button) => {{
      button.addEventListener('click', () => {{
        document.querySelectorAll('[data-filter-status]').forEach((item) => item.classList.remove('active'));
        button.classList.add('active');
        activeStatus = button.dataset.filterStatus;
        applyFilters();
      }});
    }});
    document.querySelectorAll('[data-filter-layer]').forEach((button) => {{
      button.addEventListener('click', () => {{
        document.querySelectorAll('[data-filter-layer]').forEach((item) => item.classList.remove('active'));
        button.classList.add('active');
        activeLayer = button.dataset.filterLayer;
        applyFilters();
      }});
    }});
    searchInput.addEventListener('input', applyFilters);
    applyFilters();
  </script>
</body>
</html>
"""


def main_generate(args: argparse.Namespace) -> None:
    index_content = dump_json(feature_index(args.features_root))
    html_content = generate_feature_html(args.features_root)
    index_path = project_path(args.json)
    html_path = project_path(args.html)
    if args.check:
        current_index = index_path.read_text(encoding="utf-8") if index_path.exists() else None
        current_html = html_path.read_text(encoding="utf-8") if html_path.exists() else None
        require(current_index == index_content, "Feature index JSON is out of date. Run tools/generate_feature_docs.py.")
        require(current_html == html_content, "Feature board HTML is out of date. Run tools/generate_feature_docs.py.")
        print("Feature index JSON and HTML are up to date.")
        return
    index_changed = write_text_if_changed(index_path, index_content)
    html_changed = write_text_if_changed(html_path, html_content)
    print(f"{'Generated' if index_changed else 'Unchanged'} feature index JSON: {to_project_relative(index_path)}")
    print(f"{'Generated' if html_changed else 'Unchanged'} feature board HTML: {to_project_relative(html_path)}")


def main_validate(args: argparse.Namespace) -> None:
    loaded = validate_feature_docs(args.features_root)
    print(f"Feature doc validation passed: {len(loaded)} file(s).")


def main_test(args: argparse.Namespace) -> None:
    loaded = validate_feature_docs(args.features_root)
    index_content = dump_json(feature_index(args.features_root))
    html_content = generate_feature_html(args.features_root)
    require(project_path(args.json).exists(), "feature-index.json is missing. Run tools/generate_feature_docs.py.")
    require(project_path(args.html).exists(), "FEATURES.html is missing. Run tools/generate_feature_docs.py.")
    require(project_path(args.json).read_text(encoding="utf-8") == index_content, "feature-index.json is out of date.")
    require(project_path(args.html).read_text(encoding="utf-8") == html_content, "FEATURES.html is out of date.")
    index = json.loads(index_content)
    require(index["schemaVersion"] == 1, "Feature index schemaVersion must be 1.")
    require(index["generatedBy"] == "tools/generate_feature_docs.py", "Feature index generatedBy must name the Python generator.")
    require(index["sourceDirectory"] == "docs/features", "Feature index must declare docs/features as source directory.")
    require(len(index["entries"]) == len(loaded), "Feature index entry count must match source doc count.")
    require('id="searchInput"' in html_content, "HTML must include search input.")
    require('data-filter-status="all"' in html_content, "HTML must include status filters.")
    require('data-filter-layer="all"' in html_content, "HTML must include layer filters.")
    require("feature-card" in html_content, "HTML must render feature cards.")
    require("visibleCount.textContent = 'Visible: ' + count;" in html_content, "HTML must include visible count JavaScript.")
    print("Feature doc pipeline validation passed.")
