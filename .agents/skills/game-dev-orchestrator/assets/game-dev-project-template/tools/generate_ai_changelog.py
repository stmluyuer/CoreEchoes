from __future__ import annotations

import argparse

from task_log_lib import DEFAULT_HTML_PATH, DEFAULT_INDEX_PATH, DEFAULT_LOGS_ROOT, main_generate_index


parser = argparse.ArgumentParser(description="Generate task log JSON index and HTML page.")
parser.add_argument("--logs-root", default=str(DEFAULT_LOGS_ROOT))
parser.add_argument("--json", default=str(DEFAULT_INDEX_PATH))
parser.add_argument("--html", default=str(DEFAULT_HTML_PATH))
parser.add_argument("--check", action="store_true")
main_generate_index(parser.parse_args())
