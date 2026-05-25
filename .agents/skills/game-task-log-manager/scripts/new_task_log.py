from __future__ import annotations

import argparse
from datetime import datetime

from task_log_lib import DEFAULT_LOGS_ROOT, main_new


now = datetime.now().astimezone()
default_date = now.strftime("%Y-%m-%d %H:%M:%S %z")
default_date = f"{default_date[:-2]}:{default_date[-2:]}"


parser = argparse.ArgumentParser(description="Create a new task log JSON source file.")
parser.add_argument("--title", required=True)
parser.add_argument("--actor", default="codex")
parser.add_argument("--slug", default="")
parser.add_argument("--logs-root", default=str(DEFAULT_LOGS_ROOT))
parser.add_argument("--date", default=default_date)
parser.add_argument("--priority", default="P0")
parser.add_argument("--layer", default="Workflow/Tooling")
parser.add_argument("--authority", default="N/A")
parser.add_argument("--client-decision-allowed", default="No")
parser.add_argument("--status", default="Pending verification")
parser.add_argument("--category", default="Uncategorized")
main_new(parser.parse_args())
