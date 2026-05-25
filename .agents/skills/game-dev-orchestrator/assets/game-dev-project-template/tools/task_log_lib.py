from __future__ import annotations

import html
import json
import re
from dataclasses import dataclass
from datetime import datetime
from pathlib import Path
from typing import Any


ROOT = Path(__file__).resolve().parents[1]
DEFAULT_LOGS_ROOT = Path("docs/tasks/logs")
DEFAULT_SCHEMA_PATH = Path("docs/tasks/schemas/task-log.schema.json")
DEFAULT_INDEX_PATH = Path("docs/tasks/ai-change-log.json")
DEFAULT_HTML_PATH = Path("docs/tasks/AI_CHANGELOG.html")
DATE_PATTERN = re.compile(r"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2} [+-]\d{2}:\d{2}$")
FILE_NAME_PATTERN = re.compile(r"^\d{8}-\d{6}-[A-Za-z0-9][A-Za-z0-9_-]*-[A-Za-z0-9][A-Za-z0-9_-]*\.json$")
STABLE_LOCAL_COMMIT_MARKERS = {"见 git log", "see git log", "local commit"}


@dataclass(frozen=True)
class LoadedLog:
    path: Path
    relative_path: str
    data: dict[str, Any]


def project_path(path: str | Path) -> Path:
    candidate = Path(path)
    if candidate.is_absolute():
        return candidate
    return ROOT / candidate


def to_project_relative(path: Path) -> str:
    return path.resolve().relative_to(ROOT).as_posix()


def read_json(path: str | Path) -> Any:
    with project_path(path).open("r", encoding="utf-8-sig") as stream:
        return json.load(stream)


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


def commit_state_from_hash(commit_hash: Any) -> str:
    value = str(commit_hash or "").strip()
    if re.fullmatch(r"[0-9a-fA-F]{7,40}", value):
        return "committed"
    if value in STABLE_LOCAL_COMMIT_MARKERS:
        return "committed"
    return "uncommitted"


def load_task_logs(logs_root: str | Path = DEFAULT_LOGS_ROOT) -> list[LoadedLog]:
    root = project_path(logs_root)
    if not root.exists():
        raise SystemExit(f"Task logs root does not exist: {root}")

    files = sorted(root.rglob("*.json"))
    if not files:
        raise SystemExit(f"No task log JSON files found under {root}")

    loaded: list[LoadedLog] = []
    for path in files:
        data = read_json(path)
        if not isinstance(data, dict):
            raise SystemExit(f"Task log must be a JSON object: {to_project_relative(path)}")
        loaded.append(LoadedLog(path=path, relative_path=to_project_relative(path), data=data))
    return loaded


def require(condition: bool, message: str) -> None:
    if not condition:
        raise SystemExit(message)


def validate_task_logs(
    logs_root: str | Path = DEFAULT_LOGS_ROOT,
    schema_path: str | Path = DEFAULT_SCHEMA_PATH,
) -> list[LoadedLog]:
    schema = read_json(schema_path)
    require(schema.get("title") == "Game Project Task Log", "Unexpected task log schema title.")

    required_fields = [
        "schemaVersion",
        "id",
        "date",
        "actor",
        "title",
        "priority",
        "layer",
        "authority",
        "clientDecisionAllowed",
        "status",
        "category",
        "summary",
        "reason",
        "files",
        "impact",
        "verification",
        "commit",
    ]
    scalar_fields = [
        "id",
        "date",
        "actor",
        "title",
        "priority",
        "layer",
        "authority",
        "clientDecisionAllowed",
        "status",
        "category",
        "summary",
    ]

    loaded = load_task_logs(logs_root)
    ids: dict[str, str] = {}
    for item in loaded:
        entry = item.data
        require(FILE_NAME_PATTERN.match(item.path.name) is not None, f"Bad task log filename: {item.relative_path}")
        for field in required_fields:
            require(field in entry, f"Task log '{item.relative_path}' is missing field: {field}")

        require(entry["schemaVersion"] == 1, f"Task log '{item.relative_path}' schemaVersion must be 1.")
        for field in scalar_fields:
            require(str(entry[field]).strip() != "", f"Task log '{item.relative_path}' field '{field}' cannot be empty.")
        require(DATE_PATTERN.match(entry["date"]) is not None, f"Task log '{item.relative_path}' date must include seconds and timezone.")

        log_id = entry["id"]
        if log_id in ids:
            raise SystemExit(f"Duplicate task log id '{log_id}' in '{item.relative_path}' and '{ids[log_id]}'.")
        ids[log_id] = item.relative_path

        for array_field in ["reason", "files", "impact"]:
            require(isinstance(entry[array_field], list), f"Task log '{item.relative_path}' field '{array_field}' must be an array.")
            require(len(entry[array_field]) > 0, f"Task log '{item.relative_path}' field '{array_field}' cannot be empty.")
        require(isinstance(entry["verification"], list), f"Task log '{item.relative_path}' field 'verification' must be an array.")
        require(isinstance(entry["commit"], dict), f"Task log '{item.relative_path}' field 'commit' must be an object.")
        require("message" in entry["commit"], f"Task log '{item.relative_path}' commit.message is required.")

        for changed_file in entry["files"]:
            require(isinstance(changed_file, dict), f"Task log '{item.relative_path}' has a non-object file item.")
            require(str(changed_file.get("path", "")).strip() != "", f"Task log '{item.relative_path}' has a file item without path.")
            require(str(changed_file.get("action", "")).strip() != "", f"Task log '{item.relative_path}' has a file item without action.")
        for verification in entry["verification"]:
            require(isinstance(verification, dict), f"Task log '{item.relative_path}' has a non-object verification item.")
            require("command" in verification, f"Task log '{item.relative_path}' has a verification item without command.")
            require("result" in verification, f"Task log '{item.relative_path}' has a verification item without result.")
    return loaded


def sorted_entries(logs_root: str | Path = DEFAULT_LOGS_ROOT, descending: bool = False) -> list[LoadedLog]:
    return sorted(load_task_logs(logs_root), key=lambda item: (item.data["date"], item.data["id"]), reverse=descending)


def task_log_index(logs_root: str | Path = DEFAULT_LOGS_ROOT) -> dict[str, Any]:
    entries = []
    for item in sorted_entries(logs_root):
        copied = dict(item.data)
        copied["sourcePath"] = item.relative_path
        entries.append(copied)
    return {
        "schemaVersion": 2,
        "generatedBy": "tools/generate_ai_changelog.py",
        "sourceDirectory": Path(logs_root).as_posix(),
        "entries": entries,
    }


def html_text(value: Any) -> str:
    return html.escape("" if value is None else str(value))


def data_value(value: Any) -> str:
    return html_text(value).lower()


def generate_task_log_html(logs_root: str | Path = DEFAULT_LOGS_ROOT) -> str:
    index = task_log_index(logs_root)
    cards: list[str] = []
    for entry in sorted(index["entries"], key=lambda value: (value["date"], value["id"]), reverse=True):
        files = entry.get("files", [])
        verification = entry.get("verification", [])
        commit = entry.get("commit", {})
        commit_hash = commit.get("hash") or "uncommitted"
        commit_message = commit.get("message") or "None."
        commit_note = commit.get("note") or ""
        commit_state = commit_state_from_hash(commit_hash)
        search_text = "\n".join(
            [
                str(entry.get("id", "")),
                str(entry.get("title", "")),
                str(entry.get("actor", "")),
                str(entry.get("layer", "")),
                str(entry.get("category", "")),
                str(entry.get("summary", "")),
                str(entry.get("sourcePath", "")),
                "\n".join(map(str, entry.get("reason", []))),
                "\n".join(map(str, entry.get("impact", []))),
                "\n".join(f"{f.get('path')} {f.get('action')} {f.get('note', '')}" for f in files),
            ]
        )
        reason_items = "\n".join(f"<li>{html_text(item)}</li>" for item in entry.get("reason", []))
        impact_items = "\n".join(f"<li>{html_text(item)}</li>" for item in entry.get("impact", []))
        next_items = "\n".join(f"<li>{html_text(item)}</li>" for item in entry.get("next", [])) or "<li>None.</li>"
        file_rows = "\n".join(
            f"<tr><td><code>{html_text(f.get('path'))}</code></td><td>{html_text(f.get('action'))}</td><td>{html_text(f.get('note'))}</td></tr>"
            for f in files
        )
        verification_rows = "\n".join(
            f"<tr><td><code>{html_text(v.get('command'))}</code></td><td>{html_text(v.get('result'))}</td></tr>"
            for v in verification
        )
        cards.append(
            f"""<article class="change-card" data-layer="{data_value(entry.get("layer"))}" data-status="{data_value(entry.get("status"))}" data-commit="{commit_state}" data-search="{html_text(search_text)}">
  <div class="card-topline">
    <span class="date">{html_text(entry.get("date"))}</span>
    <span class="badge priority">{html_text(entry.get("priority"))}</span>
    <span class="badge layer">{html_text(entry.get("layer"))}</span>
    <span class="badge status">{html_text(entry.get("status"))}</span>
    <span class="badge commit">{html_text(commit_hash)}</span>
  </div>
  <h2>{html_text(entry.get("title"))}</h2>
  <p class="summary">{html_text(entry.get("summary"))}</p>
  <dl class="facts">
    <div><dt>Source</dt><dd><code>{html_text(entry.get("sourcePath"))}</code></dd></div>
    <div><dt>Actor</dt><dd>{html_text(entry.get("actor"))}</dd></div>
    <div><dt>Category</dt><dd>{html_text(entry.get("category"))}</dd></div>
    <div><dt>Authority</dt><dd>{html_text(entry.get("authority"))}</dd></div>
    <div><dt>Client decision</dt><dd>{html_text(entry.get("clientDecisionAllowed"))}</dd></div>
    <div><dt>Commit</dt><dd>{html_text(commit_hash)}</dd></div>
  </dl>
  <details>
    <summary>Details</summary>
    <section><h3>Reason</h3><ul>{reason_items}</ul></section>
    <section><h3>Files</h3><table><thead><tr><th>File</th><th>Action</th><th>Note</th></tr></thead><tbody>{file_rows}</tbody></table></section>
    <section><h3>Impact</h3><ul>{impact_items}</ul></section>
    <section><h3>Verification</h3><table><thead><tr><th>Command</th><th>Result</th></tr></thead><tbody>{verification_rows}</tbody></table></section>
    <section><h3>Commit</h3><p><strong>Message:</strong> {html_text(commit_message)}</p><p><strong>Note:</strong> {html_text(commit_note)}</p></section>
    <section><h3>Next</h3><ul>{next_items}</ul></section>
  </details>
</article>"""
        )
    source = html_text(index["sourceDirectory"])
    return f"""<!doctype html>
<html lang="zh-CN">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Game Project Task Logs</title>
  <style>
    :root {{ --bg: #f6f7f9; --panel: #ffffff; --text: #1f2937; --muted: #667085; --line: #d9dee7; --accent: #1677ff; --accent-weak: #e8f2ff; --ok: #16803c; --warn: #a15c00; --shadow: 0 12px 28px rgba(15, 23, 42, 0.08); }}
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
    .stats {{ display: flex; gap: 10px; color: var(--muted); font-size: 14px; justify-content: flex-end; flex-wrap: wrap; }}
    main {{ padding: 22px 0 40px; }}
    .change-list {{ display: grid; gap: 14px; }}
    .change-card {{ background: var(--panel); border: 1px solid var(--line); border-radius: 8px; padding: 18px; box-shadow: var(--shadow); }}
    .card-topline {{ display: flex; flex-wrap: wrap; gap: 8px; align-items: center; margin-bottom: 10px; }}
    .date {{ font-weight: 650; color: var(--muted); margin-right: 4px; }}
    .badge {{ display: inline-flex; min-height: 24px; align-items: center; border-radius: 999px; padding: 0 9px; font-size: 12px; border: 1px solid var(--line); background: #f8fafc; }}
    .badge.priority {{ background: #fff4df; color: var(--warn); border-color: #f4d6a3; }}
    .badge.layer {{ background: var(--accent-weak); color: #0b5cc7; border-color: #bad8ff; }}
    .badge.status {{ background: #eaf8ef; color: var(--ok); border-color: #bfe7ca; }}
    h2 {{ margin: 0; font-size: 21px; line-height: 1.3; letter-spacing: 0; }}
    .summary {{ color: var(--muted); margin: 8px 0 14px; }}
    .facts {{ display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 10px; margin: 0 0 12px; }}
    .facts div {{ border: 1px solid var(--line); border-radius: 8px; padding: 10px; background: #fbfcfe; min-width: 0; }}
    dt {{ color: var(--muted); font-size: 12px; margin-bottom: 3px; }}
    dd {{ margin: 0; font-weight: 650; overflow-wrap: anywhere; }}
    details {{ border-top: 1px solid var(--line); padding-top: 10px; }}
    summary {{ cursor: pointer; color: var(--accent); font-weight: 650; }}
    section {{ margin-top: 14px; }}
    h3 {{ margin: 0 0 8px; font-size: 15px; letter-spacing: 0; }}
    ul {{ margin: 0; padding-left: 20px; }}
    table {{ width: 100%; border-collapse: collapse; font-size: 14px; }}
    th, td {{ border: 1px solid var(--line); text-align: left; vertical-align: top; padding: 8px; }}
    th {{ background: #f3f5f8; color: #344054; }}
    code {{ font-family: "Cascadia Mono", Consolas, monospace; font-size: 13px; overflow-wrap: anywhere; }}
    .empty {{ display: none; padding: 18px; border: 1px dashed var(--line); border-radius: 8px; background: #ffffff; color: var(--muted); text-align: center; }}
    @media (max-width: 820px) {{ .toolbar {{ grid-template-columns: 1fr; }} .stats {{ justify-content: flex-start; }} .facts {{ grid-template-columns: 1fr 1fr; }} }}
    @media (max-width: 560px) {{ .header-inner, main {{ width: min(100% - 20px, 1180px); }} h1 {{ font-size: 23px; }} .facts {{ grid-template-columns: 1fr; }} .change-card {{ padding: 14px; }} }}
  </style>
</head>
<body>
  <header>
    <div class="header-inner">
      <h1>Game Project Task Logs</h1>
      <p class="subtitle">Generated from individual JSON files under <code>{source}</code>. Edit source logs, then regenerate this page.</p>
      <div class="toolbar">
        <input id="searchInput" type="search" placeholder="Search title, file, reason, impact...">
        <div class="filters" aria-label="Layer filters">
          <button class="active" data-filter-layer="all">All</button>
          <button data-filter-layer="core">Core</button>
          <button data-filter-layer="godot">Godot</button>
          <button data-filter-layer="scene">Scene</button>
          <button data-filter-layer="tests">Tests</button>
          <button data-filter-layer="docs">Docs</button>
          <button data-filter-layer="tools">Tools</button>
        </div>
        <div class="filters" aria-label="Commit filters">
          <button class="active" data-commit-filter="all">All commits</button>
          <button data-commit-filter="committed">Committed</button>
          <button data-commit-filter="uncommitted">Uncommitted</button>
        </div>
      </div>
      <div class="stats">
        <span>Generator: tools/generate_ai_changelog.py</span>
        <span>Source: {source}</span>
        <span>Total: {len(index["entries"])}</span>
        <span id="visibleCount">Visible: {len(index["entries"])}</span>
      </div>
    </div>
  </header>
  <main>
    <div class="change-list" id="changeList">
      {chr(10).join(cards)}
    </div>
    <div class="empty" id="emptyState">No matching records.</div>
  </main>
  <script>
    const searchInput = document.getElementById('searchInput');
    const cards = Array.from(document.querySelectorAll('.change-card'));
    const visibleCount = document.getElementById('visibleCount');
    const emptyState = document.getElementById('emptyState');
    let activeLayer = 'all';
    let activeCommit = 'all';
    function applyFilters() {{
      const query = searchInput.value.trim().toLowerCase();
      let count = 0;
      cards.forEach((card) => {{
        const layer = card.dataset.layer || '';
        const commit = card.dataset.commit || '';
        const search = card.dataset.search || '';
        const matchesLayer = activeLayer === 'all' || layer.includes(activeLayer);
        const matchesCommit = activeCommit === 'all' || commit === activeCommit;
        const matchesSearch = query.length === 0 || search.toLowerCase().includes(query);
        const visible = matchesLayer && matchesCommit && matchesSearch;
        card.style.display = visible ? '' : 'none';
        if (visible) {{ count += 1; }}
      }});
      visibleCount.textContent = 'Visible: ' + count;
      emptyState.style.display = count === 0 ? 'block' : 'none';
    }}
    document.querySelectorAll('[data-filter-layer]').forEach((button) => {{
      button.addEventListener('click', () => {{
        document.querySelectorAll('[data-filter-layer]').forEach((item) => item.classList.remove('active'));
        button.classList.add('active');
        activeLayer = button.dataset.filterLayer;
        applyFilters();
      }});
    }});
    document.querySelectorAll('[data-commit-filter]').forEach((button) => {{
      button.addEventListener('click', () => {{
        document.querySelectorAll('[data-commit-filter]').forEach((item) => item.classList.remove('active'));
        button.classList.add('active');
        activeCommit = button.dataset.commitFilter;
        applyFilters();
      }});
    }});
    searchInput.addEventListener('input', applyFilters);
    applyFilters();
  </script>
</body>
</html>
"""


def parse_log_date(value: str) -> datetime:
    return datetime.strptime(value, "%Y-%m-%d %H:%M:%S %z")


def slugify(value: str) -> str:
    slug = re.sub(r"[^a-z0-9]+", "-", value.lower()).strip("-")
    return slug or "task-log"


def main_new(args: argparse.Namespace) -> None:
    parsed = parse_log_date(args.date)
    actor = slugify(args.actor)
    slug = slugify(args.slug or args.title)
    directory = project_path(args.logs_root) / parsed.strftime("%Y") / parsed.strftime("%m")
    directory.mkdir(parents=True, exist_ok=True)
    path = directory / f"{parsed.strftime('%Y%m%d')}-{parsed.strftime('%H%M%S')}-{actor}-{slug}.json"
    if path.exists():
        raise SystemExit(f"Task log already exists: {to_project_relative(path)}")
    entry = {
        "schemaVersion": 1,
        "id": f"{parsed.strftime('%Y-%m-%d')}-{slug}",
        "date": args.date,
        "actor": args.actor,
        "title": args.title,
        "priority": args.priority,
        "layer": args.layer,
        "authority": args.authority,
        "clientDecisionAllowed": args.client_decision_allowed,
        "status": args.status,
        "category": args.category,
        "summary": "TODO: Describe the task result in one sentence.",
        "reason": ["TODO: Explain why this change is needed."],
        "files": [{"path": "TODO", "action": "Modify", "note": "TODO: Explain what changed in this file."}],
        "impact": ["TODO: Explain behavior, architecture, test-flow, or runtime impact."],
        "verification": [{"command": "TODO", "result": "TODO"}],
        "commit": {"hash": "见 git log", "message": "TODO: commit message", "note": "提交后不要为了写入真实 hash 反复 amend；最终 hash 以 git log 为准。"},
        "next": ["TODO: Follow-up notes, or None."],
    }
    write_text_if_changed(path, dump_json(entry))
    print(f"Created task log: {to_project_relative(path)}")


def main_validate(args: argparse.Namespace) -> None:
    loaded = validate_task_logs(args.logs_root, args.schema_path)
    print(f"Task log validation passed: {len(loaded)} file(s).")


def main_generate_index(args: argparse.Namespace) -> None:
    index_content = dump_json(task_log_index(args.logs_root))
    html_content = generate_task_log_html(args.logs_root)
    index_path = project_path(args.json)
    html_path = project_path(args.html)
    if args.check:
        current_index = index_path.read_text(encoding="utf-8") if index_path.exists() else None
        current_html = html_path.read_text(encoding="utf-8") if html_path.exists() else None
        require(current_index == index_content, "Task log index JSON is out of date. Run tools/generate_ai_changelog.py.")
        require(current_html == html_content, "Task log HTML is out of date. Run tools/generate_ai_changelog.py.")
        print("Task log index JSON and HTML are up to date.")
        return
    index_changed = write_text_if_changed(index_path, index_content)
    html_changed = write_text_if_changed(html_path, html_content)
    print(f"{'Generated' if index_changed else 'Unchanged'} task log index JSON: {to_project_relative(index_path)}")
    print(f"{'Generated' if html_changed else 'Unchanged'} task log HTML: {to_project_relative(html_path)}")


def main_test(args: argparse.Namespace) -> None:
    loaded = validate_task_logs(args.logs_root, args.schema_path)
    index_content = dump_json(task_log_index(args.logs_root))
    html_content = generate_task_log_html(args.logs_root)
    require(not project_path("docs/tasks/TASK_EXECUTION_RECORD.md").exists(), "TASK_EXECUTION_RECORD.md has been retired. Remove it from the repo.")
    require(not project_path("tools/generate_task_record.py").exists(), "tools/generate_task_record.py has been retired. Use tools/update_task_logs.py.")
    require(project_path(args.json).read_text(encoding="utf-8") == index_content, "ai-change-log.json is out of date.")
    require(project_path(args.html).read_text(encoding="utf-8") == html_content, "AI_CHANGELOG.html is out of date.")
    index = json.loads(index_content)
    require(index["schemaVersion"] == 2, "Task log index schemaVersion must be 2.")
    require(index["generatedBy"] == "tools/generate_ai_changelog.py", "Task log index generatedBy must name the Python generator.")
    require(index["sourceDirectory"] == "docs/tasks/logs", "Task log index must declare docs/tasks/logs as source directory.")
    require(len(index["entries"]) == len(loaded), "Task log index entry count must match source log count.")
    require(commit_state_from_hash("见 git log") == "committed", "Stable local commit marker must render as committed.")
    require(commit_state_from_hash("pending") == "uncommitted", "Pending commit marker must render as uncommitted.")
    require('id="searchInput"' in html_content, "HTML must include search input.")
    require('data-filter-layer="all"' in html_content, "HTML must include layer filters.")
    require("change-card" in html_content, "HTML must render change cards.")
    require("visibleCount.textContent = 'Visible: ' + count;" in html_content, "HTML must include visible count JavaScript.")
    print("Task log pipeline validation passed.")
