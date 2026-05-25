from __future__ import annotations

import argparse

from task_log_lib import (
    DEFAULT_HTML_PATH,
    DEFAULT_INDEX_PATH,
    DEFAULT_LOGS_ROOT,
    DEFAULT_SCHEMA_PATH,
    main_test,
)


parser = argparse.ArgumentParser(description="Validate task log sources and generated outputs.")
parser.add_argument("--logs-root", default=str(DEFAULT_LOGS_ROOT))
parser.add_argument("--schema-path", default=str(DEFAULT_SCHEMA_PATH))
parser.add_argument("--json", default=str(DEFAULT_INDEX_PATH))
parser.add_argument("--html", default=str(DEFAULT_HTML_PATH))
main_test(parser.parse_args())
