from __future__ import annotations

import argparse

from feature_doc_lib import (
    DEFAULT_FEATURE_HTML_PATH,
    DEFAULT_FEATURE_INDEX_PATH,
    DEFAULT_FEATURES_ROOT,
    main_generate,
    main_test,
    main_validate,
)


def main() -> None:
    parser = argparse.ArgumentParser(description="Validate feature docs, regenerate the JSON index and HTML board, then verify outputs.")
    parser.add_argument("--features-root", default=str(DEFAULT_FEATURES_ROOT))
    parser.add_argument("--json", default=str(DEFAULT_FEATURE_INDEX_PATH))
    parser.add_argument("--html", default=str(DEFAULT_FEATURE_HTML_PATH))
    args = parser.parse_args()
    args.check = False

    main_validate(args)
    main_generate(args)
    main_test(args)


if __name__ == "__main__":
    main()
