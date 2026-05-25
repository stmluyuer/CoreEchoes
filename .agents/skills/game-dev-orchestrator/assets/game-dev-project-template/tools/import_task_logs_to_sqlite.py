from __future__ import annotations

import argparse
import sqlite3
from pathlib import Path

from task_log_lib import DEFAULT_LOGS_ROOT, dump_json, load_task_logs, project_path


parser = argparse.ArgumentParser(description="Import task logs into a local SQLite index.")
parser.add_argument("--logs-root", default=str(DEFAULT_LOGS_ROOT))
parser.add_argument("--database", default="Temp/task_logs.sqlite")
args = parser.parse_args()

database = project_path(args.database)
database.parent.mkdir(parents=True, exist_ok=True)
rows = load_task_logs(args.logs_root)

with sqlite3.connect(database) as connection:
    connection.execute(
        """
        CREATE TABLE IF NOT EXISTS task_logs (
          id TEXT PRIMARY KEY,
          date TEXT NOT NULL,
          actor TEXT NOT NULL,
          title TEXT NOT NULL,
          layer TEXT NOT NULL,
          category TEXT NOT NULL,
          status TEXT NOT NULL,
          commit_hash TEXT,
          commit_message TEXT,
          source_path TEXT NOT NULL,
          json TEXT NOT NULL
        )
        """
    )
    connection.execute("DELETE FROM task_logs")
    connection.executemany(
        """
        INSERT INTO task_logs (
          id, date, actor, title, layer, category, status,
          commit_hash, commit_message, source_path, json
        ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
        """,
        [
            (
                item.data["id"],
                item.data["date"],
                item.data["actor"],
                item.data["title"],
                item.data["layer"],
                item.data["category"],
                item.data["status"],
                item.data.get("commit", {}).get("hash"),
                item.data.get("commit", {}).get("message"),
                item.relative_path,
                dump_json(item.data),
            )
            for item in rows
        ],
    )

print(f"Imported {len(rows)} task logs into SQLite: {Path(args.database).as_posix()}")
