from __future__ import annotations

import argparse

from task_log_lib import DEFAULT_LOGS_ROOT, DEFAULT_SCHEMA_PATH, main_validate


parser = argparse.ArgumentParser(description="Validate task log JSON source files.")
parser.add_argument("--logs-root", default=str(DEFAULT_LOGS_ROOT))
parser.add_argument("--schema-path", default=str(DEFAULT_SCHEMA_PATH))
main_validate(parser.parse_args())
