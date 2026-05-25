from __future__ import annotations

import argparse

from feature_doc_lib import (
    DEFAULT_FEATURE_HTML_PATH,
    DEFAULT_FEATURE_INDEX_PATH,
    DEFAULT_FEATURES_ROOT,
    main_generate,
)


def main() -> None:
    parser = argparse.ArgumentParser(description="Generate feature design JSON index and local HTML board.")
    parser.add_argument("--features-root", default=str(DEFAULT_FEATURES_ROOT))
    parser.add_argument("--json", default=str(DEFAULT_FEATURE_INDEX_PATH))
    parser.add_argument("--html", default=str(DEFAULT_FEATURE_HTML_PATH))
    parser.add_argument("--check", action="store_true")
    main_generate(parser.parse_args())


if __name__ == "__main__":
    main()
