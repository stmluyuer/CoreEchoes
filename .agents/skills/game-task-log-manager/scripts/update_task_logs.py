from __future__ import annotations

import argparse

from task_log_lib import (
    DEFAULT_HTML_PATH,
    DEFAULT_INDEX_PATH,
    DEFAULT_LOGS_ROOT,
    DEFAULT_SCHEMA_PATH,
    main_generate_index,
    main_test,
    main_validate,
)


def main() -> None:
    parser = argparse.ArgumentParser(description="Validate task logs, regenerate the JSON index and HTML view, then verify outputs.")
    parser.add_argument("--logs-root", default=str(DEFAULT_LOGS_ROOT))
    parser.add_argument("--schema-path", default=str(DEFAULT_SCHEMA_PATH))
    parser.add_argument("--json", default=str(DEFAULT_INDEX_PATH))
    parser.add_argument("--html", default=str(DEFAULT_HTML_PATH))
    args = parser.parse_args()
    args.check = False

    main_validate(args)
    main_generate_index(args)
    main_test(args)


if __name__ == "__main__":
    main()
